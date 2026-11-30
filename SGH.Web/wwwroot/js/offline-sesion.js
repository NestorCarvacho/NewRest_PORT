import { crearApi } from "./core/api.js";
import { instalarColaOffline } from "./core/colaOffline.js";
import { instalarEstadoRed } from "./core/estadoRed.js";
import { instalarAvisoOffline } from "./core/avisoOffline.js";

var api = crearApi();
instalarEstadoRed();
instalarAvisoOffline();
instalarColaOffline(api.enviar.bind(api));