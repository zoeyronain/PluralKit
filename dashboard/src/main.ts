// polyfill for replaceAll
import replaceAll from 'core-js-pure/es/string/virtual/replace-all.js';
if (!String.prototype.replaceAll)
  String.prototype.replaceAll = replaceAll;

import App from './App.svelte'

const app = new App({
  target: document.getElementById('app')
})

export default app
