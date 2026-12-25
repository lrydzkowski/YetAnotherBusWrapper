import { check, sleep } from 'k6';
import http from 'k6/http';
import { requireUrl, sendMessage } from './shared.js';

const consumptionTimeoutSeconds = 30;

export const options = {
  vus: 1,
  iterations: 1,
  thresholds: { checks: ['rate==1'] },
};

export default function () {
  verifyDelivery('queue', requireUrl('QUEUE_CONSUMER_API_URL'));
  verifyDelivery('topic', requireUrl('TOPIC_CONSUMER_API_URL'));
}

const verifyDelivery = (entity, consumerUrl) => {
  const initialCount = getConsumedCount(consumerUrl);
  const response = sendMessage(entity);

  check(response, { [`${entity}: Sender API accepted the message`]: (r) => r.status === 202 });
  check(null, { [`${entity}: consumer received the message`]: () => waitForConsumption(consumerUrl, initialCount) });
};

const waitForConsumption = (consumerUrl, initialCount) => {
  for (let second = 0; second < consumptionTimeoutSeconds; second++) {
    if (getConsumedCount(consumerUrl) > initialCount) {
      return true;
    }

    sleep(1);
  }

  return false;
};

const getConsumedCount = (consumerUrl) => {
  const response = http.get(`${consumerUrl}/messages/count`);
  if (response.status !== 200) {
    throw new Error(`${consumerUrl}/messages/count returned HTTP ${response.status}: ${response.error}`);
  }

  return response.json('count');
};
