export type LoginResponse = {
  kullaniciId: string
  adSoyad: string
  eposta: string
  token: string
  refreshToken: string
  tokenSonGecerlilikTarihi: string
}