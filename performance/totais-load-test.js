import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  vus: 10,
  duration: '10s',
};

export default function () {

  const res = http.get('http://localhost:5135/api/v1/Totais/pessoas');

  check(res, {
    'status 200': (r) => r.status === 200,
    'respondeu em menos de 500ms': (r) => r.timings.duration < 500,
  });

  sleep(1);
}
