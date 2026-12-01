#include <Arduino.h>
#include "button.h"
#include "http.h"
#include "types.h" 
#include "reader.h"
#include "wifi_connection.h"
#include "mqtt.h"
#include "display.h"

QueueHandle_t eventQueue, displayQueue, httpQueue;

bool aulaAtiva = false;
char sessionId[GUID_LEN] = {""};
char professorTagIds[MAX_PROFESSOR_TAGS][UID_LEN] = {};
uint8_t professorTagCount = 0;

bool portaFechada = true; 

Fluxo      fluxo = FLUXO_OCIOSO;
TickType_t prazo = 0;                 // instante limite do passo atual
char       tagPendente[UID_LEN] = {""};// passo 2: tag de quem iniciou
bool       finalizarAula = false;      // passo 4: intenção de finalizar a aula
bool       abrirComAulaAtiva = false;
char       sessionIdParaRequisicao[GUID_LEN] = {""};
int        requestId = 0;              // incrementa a cada requisição
int        requestPendente = -1;       // requisição que estamos aguardando

bool tagProfessorAutorizada(const char* uid) {
  for (uint8_t i = 0; i < professorTagCount; i++) {
    if (strcmp(uid, professorTagIds[i]) == 0) {
      return true;
    }
  }
  return false;
}

void atualizarDisplayExterno() {
  mostrar(LADO_EXTERNO,
          portaFechada ? "Porta Fechada" : "Porta Aberta",
          aulaAtiva ? "Aula em curso" : (portaFechada ? ">> Bloqueado  <<" : ">>  Liberado  <<"));
}

void atualizarDisplayInterno() {
  mostrar(LADO_INTERNO,
          aulaAtiva ? "Aproxime uma tag" : "Nenhuma aula",
          aulaAtiva ? ">>            <<" : "em andamento");
}

void armarPrazo(uint32_t ms) {
  prazo = xTaskGetTickCount() + pdMS_TO_TICKS(ms);
};

void voltarAoEstadoOcioso() {
  fluxo = FLUXO_OCIOSO;
  tagPendente[0] = '\0';
  finalizarAula = false;
  abrirComAulaAtiva = false;
  sessionIdParaRequisicao[0] = '\0';
  requestPendente = -1;
  atualizarDisplayExterno();
  atualizarDisplayInterno();
};

void enviarRequisicaoTrancarPorta() {
  HttpRequest req = {};
  req.requestId = ++requestId;
  req.action = HTTP_REGISTRAR_FECHAMENTO;
  strlcpy(req.uid, tagPendente, sizeof(req.uid));

  if (finalizarAula) {
    strlcpy(req.sessionId, sessionId, sizeof(req.sessionId));
  }

  if (xQueueSend(httpQueue, &req, 0) != pdTRUE) {
    mostrar(LADO_EXTERNO, "Sistema ocupado", "Tente de novo", 2000);
    voltarAoEstadoOcioso();
    return;
  }

  requestPendente = req.requestId;
  fluxo = FLUXO_TRANCAR_AGUARDA_HTTP;
  armarPrazo(TIMEOUT_HTTP_MS);
  mostrar(LADO_EXTERNO, "Validando...", "Aguarde");
};

void enviarRequisicaoAbrirPorta() {
  HttpRequest req = {};
  req.requestId = ++requestId;
  req.action = HTTP_REGISTRAR_ABERTURA;
  strlcpy(req.uid, tagPendente, sizeof(req.uid));

  if (abrirComAulaAtiva && sessionIdParaRequisicao[0] != '\0') {
    strlcpy(req.sessionId, sessionIdParaRequisicao, sizeof(req.sessionId));
  }

  if (xQueueSend(httpQueue, &req, 0) != pdTRUE) {
    mostrar(LADO_EXTERNO, "Sistema ocupado", "Tente de novo", 2000);
    voltarAoEstadoOcioso();
    return;
  }

  requestPendente = req.requestId;
  fluxo = FLUXO_ABRIR_AGUARDA_HTTP;
  armarPrazo(TIMEOUT_HTTP_MS);
  mostrar(LADO_EXTERNO, "Validando...", "Aguarde");
};

void enviarRequisicaoPresenca(const char* uid) {
  HttpRequest req = {};
  req.requestId = ++requestId;
  req.action = HTTP_REGISTRAR_PRESENCA;
  strlcpy(req.uid, uid, sizeof(req.uid));
  strlcpy(req.sessionId, sessionId, sizeof(req.sessionId));

  if (xQueueSend(httpQueue, &req, 0) != pdTRUE) {
    mostrar(LADO_INTERNO, "Sistema ocupado", "Tente de novo", 2000);
    voltarAoEstadoOcioso();
    return;
  }

  requestPendente = req.requestId;
  fluxo = FLUXO_PRESENCA_AGUARDA_HTTP;
  armarPrazo(TIMEOUT_HTTP_MS);
  mostrar(LADO_INTERNO, "Registrando...", "Aguarde");
};

void controllerTask(void*) {
  mostrar(LADO_INTERNO, "Sistema de", "Presenca pronto", 3000);
  mostrar(LADO_EXTERNO, "Sistema de", "Presenca pronto", 3000);

  mostrar(LADO_INTERNO, "Nenhuma aula",  "em andamento", 0);
  atualizarDisplayExterno();

  AppEvent ev;
  for (;;) {
    // Sem fluxo em andamento: espera para sempre. Com fluxo: espera só até o prazo.
    TickType_t tempoEspera = portMAX_DELAY;
    if (fluxo != FLUXO_OCIOSO) {
      int32_t restante = (int32_t)(prazo - xTaskGetTickCount());
      tempoEspera = restante > 0 ? (TickType_t)restante : 0;
    }

    if (xQueueReceive(eventQueue, &ev, tempoEspera) != pdTRUE) {
      Serial.printf("[ctrl] timeout no fluxo (estado %d)\n", (int)fluxo);
      if (fluxo == FLUXO_PRESENCA_AGUARDA_HTTP) {
        mostrar(LADO_INTERNO, "Sem resposta", "Tente de novo", 2000);
        voltarAoEstadoOcioso();
      } else if (fluxo == FLUXO_TRANCAR_AGUARDA_HTTP || fluxo == FLUXO_ABRIR_AGUARDA_HTTP) {
        mostrar(LADO_EXTERNO, "Sem resposta", "Tente de novo", 2000);
        voltarAoEstadoOcioso();
      } else {
        mostrar(LADO_EXTERNO, "Tempo esgotado", "", 2000);
        voltarAoEstadoOcioso();
      }
      continue;
    }

    switch (ev.type) {
      case EVT_TAG:
        Serial.printf("[ctrl] tag %s no leitor %s\n", ev.tag.uid, ev.tag.lado == LADO_INTERNO ? "interno" : "externo");

        if (fluxo != FLUXO_OCIOSO) break; // ignora caso ja tenha algum fluxo em andamento (ex.: confirmacao de fechar a porta)

        if (ev.tag.lado == LADO_INTERNO) {
          if (!aulaAtiva || sessionId[0] == '\0') {
            mostrar(LADO_INTERNO, "Nenhuma aula", "em andamento", 2000);
          } else {
            enviarRequisicaoPresenca(ev.tag.uid);
          }
        } else if (ev.tag.lado == LADO_EXTERNO) {
          if (portaFechada) {
            strlcpy(tagPendente, ev.tag.uid, sizeof(tagPendente));

            fluxo = FLUXO_CONFIRMA_ABRIR;
            armarPrazo(TIMEOUT_CONFIRMACAO_MS);
            mostrar(LADO_EXTERNO, "Abrir a sala?", "CONFIRMA/CANCELA");
          } else {
            strlcpy(tagPendente, ev.tag.uid, sizeof(tagPendente));

            fluxo = FLUXO_CONFIRMA_FECHAR;
            armarPrazo(TIMEOUT_CONFIRMACAO_MS);
            mostrar(LADO_EXTERNO, "Fechar a sala?", "CONFIRMA/CANCELA");
          }
        }
        
        break;

      case EVT_BTN_CONFIRMA:
        // aguardando desenvolvimento da buttonTask para testar
        if (fluxo == FLUXO_CONFIRMA_ABRIR) {
          if (aulaAtiva) {
            if (tagProfessorAutorizada(tagPendente)) {
              portaFechada = false;
              mostrar(LADO_EXTERNO, "Sala destrancada", "", 2000);
              voltarAoEstadoOcioso();
            } else {
              abrirComAulaAtiva = true;
              strlcpy(sessionIdParaRequisicao, sessionId, sizeof(sessionIdParaRequisicao));
              enviarRequisicaoAbrirPorta();
            }
          } else {
            abrirComAulaAtiva = false;
            sessionIdParaRequisicao[0] = '\0';
            enviarRequisicaoAbrirPorta();
          }
        } else if (fluxo == FLUXO_CONFIRMA_FECHAR) {
          if (aulaAtiva) {
            fluxo = FLUXO_CONFIRMA_FINALIZAR;
            armarPrazo(TIMEOUT_CONFIRMACAO_MS);
            mostrar(LADO_EXTERNO, "Finalizar aula?", "CONFIRMA/CANCELA");
          } else {
            finalizarAula = false;
            enviarRequisicaoTrancarPorta();
          }
        } else if (fluxo == FLUXO_CONFIRMA_FINALIZAR) {
          finalizarAula = aulaAtiva;
          enviarRequisicaoTrancarPorta();
        }
        break;

      case EVT_BTN_CANCELA:
        // aguardando desenvolvimento da buttonTask para testar
        if (fluxo == FLUXO_CONFIRMA_ABRIR) {
          mostrar(LADO_EXTERNO, "Cancelado", "", 2000);
          voltarAoEstadoOcioso();
        } else if (fluxo == FLUXO_CONFIRMA_FECHAR) {
          mostrar(LADO_EXTERNO, "Cancelado", "", 2000);
          voltarAoEstadoOcioso();
        } else if (fluxo == FLUXO_CONFIRMA_FINALIZAR) {
          finalizarAula = false;
          enviarRequisicaoTrancarPorta();
        }
        break;

      case EVT_INICIAR_REGISTRO_AULA:
        if (aulaAtiva) {
          Serial.printf("[ctrl] evento de aula iniciada recebido, mas já havia aula ativa (ativa: %s, recebida: %s).\n", sessionId, ev.aula.sessionId);
          break;
        }

        aulaAtiva = true;
        strlcpy(sessionId, ev.aula.sessionId, sizeof(ev.aula.sessionId));
        memcpy(professorTagIds, ev.aula.professorTagIds, sizeof(professorTagIds));
        professorTagCount = ev.aula.professorTagCount;

        mostrar(LADO_INTERNO, "Aula iniciada", "", 3000);               // temporaria
        mostrar(LADO_INTERNO, "Aproxime uma tag", ">>            <<");  // permanente
        if (fluxo == FLUXO_OCIOSO) {
          atualizarDisplayExterno();
        }
        Serial.printf("[ctrl] aula com id %s iniciada para %u professor(es).\n", ev.aula.sessionId, (unsigned)professorTagCount);
        break;

      case EVT_FINALIZAR_REGISTRO_AULA:
        if (!aulaAtiva) {
          Serial.println("[ctrl] evento de aula finalizada recebido, mas não havia aula ativa.");
          break;
        }

        if (strcmp(sessionId, ev.aula.sessionId) != 0) {
          Serial.printf("[ctrl] evento de aula finalizada recebido, mas o id da aula não corresponde à aula ativa (ativa: %s, recebida: %s).\n", sessionId, ev.aula.sessionId);
          break;
        }
        
        aulaAtiva = false;
        strlcpy(sessionId, "", sizeof(sessionId));
        memset(professorTagIds, 0, sizeof(professorTagIds));
        professorTagCount = 0;

        mostrar(LADO_INTERNO, "Aula finalizada", "Obrigado!", 3000);     // temporaria
        mostrar(LADO_INTERNO, "Nenhuma aula",  "em andamento");          // permanente
        if (fluxo == FLUXO_OCIOSO) {
          atualizarDisplayExterno();
        }
        Serial.printf("[ctrl] aula com id %s finalizada (%u professor(es) registrados).\n", ev.aula.sessionId, (unsigned)ev.aula.professorTagCount);
        break;

      case EVT_HTTP_RESULTADO:
        // aguardando desenvolvimento da httpTask para testar
        // Ignora resultado atrasado/de outra requisição (ex.: já estourou o timeout)
        if ((fluxo != FLUXO_TRANCAR_AGUARDA_HTTP && fluxo != FLUXO_ABRIR_AGUARDA_HTTP && fluxo != FLUXO_PRESENCA_AGUARDA_HTTP) || ev.http.requestId != requestPendente) {
          Serial.printf("[ctrl] resultado HTTP ignorado (id %d, esperado %d)\n", ev.http.requestId, requestPendente);
          break;
        }

        if (fluxo == FLUXO_PRESENCA_AGUARDA_HTTP) {
          if (ev.http.falhaDeRede) {
            mostrar(LADO_INTERNO, "Sem conexão de", "internet", 2000);
          } else if (ev.http.httpStatus == 200 && strcmp(ev.http.mensagem, "check-in") == 0) {
            mostrar(LADO_INTERNO, "Check-in", "Presenca OK", 3000);
          } else if (ev.http.httpStatus == 200 && strcmp(ev.http.mensagem, "check-out") == 0) {
            mostrar(LADO_INTERNO, "Check-out", "Presenca OK", 3000);
          } else if (ev.http.httpStatus > 300) {
            mostrar(LADO_INTERNO, ev.http.mensagem, "Falha presenca", 3000);
          } else {
            mostrar(LADO_INTERNO, "Resposta invalida", "", 2000);
          }
          voltarAoEstadoOcioso();
          break;
        }

        if (ev.http.httpStatus == 200) {
          portaFechada = fluxo == FLUXO_TRANCAR_AGUARDA_HTTP ? true : false;
          mostrar(
            LADO_EXTERNO,
            fluxo == FLUXO_TRANCAR_AGUARDA_HTTP ? "Sala trancada" : "Sala destrancada",
            "",
            2000);
          voltarAoEstadoOcioso();
        } else if (ev.http.httpStatus == 400) {
          mostrar(LADO_EXTERNO, "Acesso negado", ev.http.mensagem, 2000);
          voltarAoEstadoOcioso();
        } else {
          mostrar(
            LADO_EXTERNO, 
            fluxo == FLUXO_TRANCAR_AGUARDA_HTTP ? "Falha ao trancar" : "Falha ao abrir",
            "Tente de novo",
            2000);
          voltarAoEstadoOcioso();
        }
        break;

      default:
        break;
    }

    Serial.println("[ctrl] aguardando evento...");
  }
}

void setup() {
  Serial.begin(115200);  
  
  eventQueue    = xQueueCreate(16, sizeof(AppEvent));
  displayQueue  = xQueueCreate(8,  sizeof(DisplayMsg));
  httpQueue     = xQueueCreate(8,  sizeof(HttpRequest));

  displayInit();
  readersInit();
  buttonsInit(); 

   xTaskCreatePinnedToCore(displayTask,    "display",  4096, nullptr, 1, nullptr, 1);

  mostrar(LADO_INTERNO, "Conectando a", "Internet...");
  mostrar(LADO_EXTERNO, "Conectando a", "Internet...");

  connectToWiFi();
  mqttInit();

  xTaskCreatePinnedToCore(readerTask,     "reader",   4096, nullptr, 3, &readerTaskHandle, 1);
  xTaskCreatePinnedToCore(buttonTask,     "button",   2048, nullptr, 2, nullptr, 1);
  xTaskCreatePinnedToCore(controllerTask, "ctrl",     4096, nullptr, 2, nullptr, 1);
  xTaskCreatePinnedToCore(httpTask,       "http",     8192, nullptr, 2, nullptr, 0);
  xTaskCreatePinnedToCore(mqttTask,       "mqtt",     4096, nullptr, 2, nullptr, 0);

  configureReadersIRQs();
}

void loop() { vTaskDelete(NULL); }