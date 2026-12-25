import { check } from 'k6';
import exec from 'k6/execution';
import { sendMessage } from './shared.js';

export const options = {
  scenarios: {
    performance: {
      executor: 'constant-arrival-rate',
      rate: 50,
      timeUnit: '1s',
      duration: '1h',
      preAllocatedVUs: 20,
      maxVUs: 100,
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500'],
    'http_req_duration{name:send-queue}': [],
    'http_req_duration{name:send-topic}': [],
  },
  summaryTrendStats: ['avg', 'min', 'med', 'max', 'p(90)', 'p(95)', 'p(99)'],
};

export default function () {
  const entity = exec.scenario.iterationInTest % 2 === 0 ? 'queue' : 'topic';
  const response = sendMessage(entity);

  check(response, { 'Sender API accepted the message': (r) => r.status === 202 });
}
