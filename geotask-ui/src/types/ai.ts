export type AiAnalizSonucu = {
  mekanKategorileri: string[]
  aramaAnahtarKelimeleri: string[]
  yaricapMetre: number
  ozet: string | null
  guvenSkoru: number
  kullanilanModel: string
  aciliyetDuzeyi: number
}