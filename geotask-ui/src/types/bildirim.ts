export type Bildirim = {
  id: string
  gorevId: string
  konumKontrolId: string | null
  mesaj: string
  tetiklenmeEnlemi: number
  tetiklenmeBoylami: number
  okunduMu: boolean
  okunmaTarihi: string | null
  durum: number
  onaylanmaTarihi: string | null
  reddetmeTarihi: string | null
  olusturmaTarihi: string
}