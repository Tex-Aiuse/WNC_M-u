// Cookie stm_anon do server cấp (HttpOnly, GUID) ở AnonIdMiddleware.
// File này chỉ cung cấp helper kiểm tra trạng thái phiên ẩn danh phía client (không đọc được HttpOnly cookie).
import { apiGet } from './api.js';

export async function baoDamPhienAnDanh() {
  try {
    await apiGet('/api/nhom-mau');
    return true;
  } catch {
    return false;
  }
}
