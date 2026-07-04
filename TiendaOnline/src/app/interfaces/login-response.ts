import { UsuarioRespuesta } from './usuario-respuesta';

export interface LoginResponse {
  mensaje: string;
  token: string;
  expira: string;
  usuario: UsuarioRespuesta;
}