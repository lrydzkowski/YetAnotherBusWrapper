import http from 'k6/http';

const payloadSizeBytes = 1024;

export const sendMessage = (entity) =>
  http.post(`${requireUrl('SENDER_API_URL')}/messages/${entity}`, JSON.stringify({ payloadSizeBytes }), {
    headers: { 'Content-Type': 'application/json' },
    tags: { name: `send-${entity}` },
  });

export const requireUrl = (name) => {
  const url = __ENV[name];
  if (!url) {
    throw new Error(`Environment variable ${name} is required.`);
  }

  return url;
};
