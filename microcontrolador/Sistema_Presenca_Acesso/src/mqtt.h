#ifndef MQTT_H
#define MQTT_H

#include <Arduino.h>
#include <WiFi.h>
#include <PubSubClient.h>
#include <ArduinoJson.h>
#include "types.h"
#include "wifi_connection.h"
#include "display.h"

extern QueueHandle_t eventQueue;   // definida no main.cpp principal
extern WiFiClient espClient;       // definida no wifi_connection.h

// ----------------------------------------------------------------------------
// Configuração
// ----------------------------------------------------------------------------
static PubSubClient client(espClient);

// MQTT Broker
const char *mqtt_broker = "192.168.15.3";
const char *topic = "esp-room-b102";
const char *mqtt_username = "esp32";
const char *mqtt_password = "1234";
const int mqtt_port = 1883;

String client_id = "esp32-client-";

static bool parseEventType(const char* value, EventType& type) {
  if (strcmp(value, "EVT_INICIAR_REGISTRO_AULA") == 0) {
    type = EVT_INICIAR_REGISTRO_AULA;
  }
  else if (strcmp(value, "EVT_FINALIZAR_REGISTRO_AULA") == 0) {
    type = EVT_FINALIZAR_REGISTRO_AULA;
  }
  else {
    return false;
  }

  return true;
}

void callback(char *topic, byte *payload, unsigned int length) {
  JsonDocument doc;

  DeserializationError error = deserializeJson(doc, payload, length);

  if (error) {
    Serial.print("Erro ao parsear JSON: ");
    Serial.println(error.c_str());
    return;
  }

  const char* sessionEvent = doc["sessionEvent"];

  if (sessionEvent == nullptr) {
    Serial.println("Evento não informado no payload.");
    return;
  }

  AppEvent ev{};

  if (!parseEventType(sessionEvent, ev.type)) {
    Serial.printf("Evento desconhecido: %s\n", sessionEvent);
    return;
  }

  if (ev.type == EVT_INICIAR_REGISTRO_AULA || ev.type == EVT_FINALIZAR_REGISTRO_AULA) {
    const char* sessionId = doc["sessionId"];

    if (sessionId == nullptr) {
      Serial.println("sessionId não informado.");
      return;
    }

    JsonVariant professorTagValue = doc["professorTagIds"];
    if (!professorTagValue.is<JsonArray>()) {
      Serial.println("[mqtt] professorTagIds deve ser uma lista de textos.");
      return;
    }

    JsonArray professorTagIds = professorTagValue.as<JsonArray>();
    if (professorTagIds.size() == 0 || professorTagIds.size() > MAX_PROFESSOR_TAGS) {
      Serial.printf("[mqtt] professorTagIds deve conter entre 1 e %u tags.\n", (unsigned)MAX_PROFESSOR_TAGS);
      return;
    }

    for (JsonVariant professorTag : professorTagIds) {
      if (!professorTag.is<const char*>()) {
        Serial.println("[mqtt] cada item de professorTagIds deve ser texto.");
        return;
      }

      const char* tagId = professorTag.as<const char*>();
      if (tagId == nullptr) {
        Serial.println("[mqtt] professorTagIds não pode conter valor nulo.");
        return;
      }

      size_t tagLength = strlen(tagId);
      if (tagLength == 0 || tagLength >= UID_LEN) {
        Serial.printf("[mqtt] professorTagIds contém tag inválida (máximo de %u caracteres).\n", (unsigned)(UID_LEN - 1));
        return;
      }

      strlcpy(ev.aula.professorTagIds[ev.aula.professorTagCount], tagId, UID_LEN);
      ev.aula.professorTagCount++;
    }

    strlcpy(ev.aula.sessionId, sessionId, sizeof(ev.aula.sessionId));
  }

  if (xQueueSend(eventQueue, &ev, 0) != pdTRUE) {
    Serial.println("[mqtt] eventQueue cheia, evento descartado.");
  }
}

static void connectToBroker() {
  Serial.printf("Trying to connect client %s to the public MQTT broker\n", client_id.c_str());

  if (client.connect(client_id.c_str(), mqtt_username, mqtt_password)) {
    Serial.println("Local broker connected");
  } else {
    Serial.print("failed with state ");
    Serial.println(client.state());
  }
}

void mqttTask(void*) {
  uint32_t ultimaTentativa = 0;

  for (;;) {
    // 1) Wi-Fi
    if (WiFi.status() != WL_CONNECTED) {
      Serial.println("[mqtt] WiFi desconectado, tentando reconectar...");
      mostrar(LADO_EXTERNO, "Wifi desconectado", "reconectando...", 3000);
      mostrar(LADO_INTERNO, "Wifi desconectado", "reconectando...", 3000);
      connectToWiFi();
      vTaskDelay(pdMS_TO_TICKS(500));
      continue;
    }

    // 2) Reconexão MQTT com backoff simples (sem bloquear em while)
    if (!client.connected()) {
      Serial.println("[mqtt] Broker desconectado, tentando reconectar...");
      if (millis() - ultimaTentativa > 5000) {
        ultimaTentativa = millis();
        connectToBroker();
      }
      vTaskDelay(pdMS_TO_TICKS(100));
      continue;
    }

    // 3) Mantém a conexão e processa recebidos
    client.loop();

    vTaskDelay(pdMS_TO_TICKS(10));  // cede CPU às outras tasks
  }
}

static void mqttInit() {
  client.setServer(mqtt_broker, mqtt_port);
  client.setCallback(callback);

  // connect to the broker
  client_id += String(WiFi.macAddress());
  while (!client.connected()) {
    connectToBroker();
    delay(2000);
  }

  // Publish and subscribe
  //client.publish(topic, "Hi, I'm ESP32 ^^");
  client.subscribe(topic);
}

#endif