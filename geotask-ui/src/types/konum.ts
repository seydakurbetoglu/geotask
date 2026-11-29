export type TetiklenenBildirim = {
  id?: string
  mesaj?: string
}

export type KonumKontrolResponse = {
  tetiklenenBildirimler: TetiklenenBildirim[]
  kontrolEdilenGorevSayisi: number
  eslesenMekanSayisi: number
}