import { useState } from 'react'

import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Paper,
  TextField,
  Typography,
} from '@mui/material'

import AssignmentRoundedIcon from '@mui/icons-material/AssignmentRounded'
import NotificationsRoundedIcon from '@mui/icons-material/NotificationsRounded'
import CheckCircleRoundedIcon from '@mui/icons-material/CheckCircleRounded'
import Chip from '@mui/material/Chip'

import PsychologyRoundedIcon
  from '@mui/icons-material/PsychologyRounded'

import type { AiAnalizSonucu }
  from '../types/ai'

import api from '../api/api'
import type { Gorev } from '../types/gorev'
import type { Bildirim } from '../types/bildirim'

type DashboardPageProps = {
  gorevler: Gorev[]
  bildirimler: Bildirim[]
  setGorevler: React.Dispatch<
    React.SetStateAction<Gorev[]>
  >
}

function DashboardPage({
  gorevler,
  bildirimler,
  setGorevler,
}: DashboardPageProps) {
  const [yeniGorevMetni, setYeniGorevMetni] =
    useState('')

  const [
    yeniGorevAciklama,
    setYeniGorevAciklama,
  ] = useState('')

  const [
    gorevEkleniyor,
    setGorevEkleniyor,
  ] = useState(false)

  const [gorevMesaji, setGorevMesaji] =
    useState('')

  const [gorevHatasi, setGorevHatasi] =
    useState('')

  const [
    aiAnalizSonucu,
    setAiAnalizSonucu,
  ] = useState<AiAnalizSonucu | null>(
    null,
  )

  const [
    analizEdiliyor,
    setAnalizEdiliyor,
  ] = useState(false)

  const adSoyad =
    localStorage.getItem('adSoyad') ??
    'Kullanıcı'

  const aktifGorevSayisi = gorevler.filter(
    (gorev) => gorev.durum === 1,
  ).length

  const tetiklenenGorevSayisi =
    gorevler.filter(
      (gorev) => gorev.durum === 2,
    ).length

  const tamamlananGorevSayisi =
    gorevler.filter(
      (gorev) => gorev.durum === 3,
    ).length

  const okunmamisBildirimSayisi =
    bildirimler.filter(
      (bildirim) => !bildirim.okunduMu,
    ).length

  const kartlar = [
    {
      baslik: 'Aktif Görev',
      deger: aktifGorevSayisi,
      ikon: <AssignmentRoundedIcon />,
    },
    {
      baslik: 'Tetiklenen',
      deger: tetiklenenGorevSayisi,
      ikon: <NotificationsRoundedIcon />,
    },
    {
      baslik: 'Tamamlanan',
      deger: tamamlananGorevSayisi,
      ikon: <CheckCircleRoundedIcon />,
    },
    {
      baslik: 'Okunmamış Bildirim',
      deger: okunmamisBildirimSayisi,
      ikon: <NotificationsRoundedIcon />,
    },
  ]

  const goreviAnalizEt = async () => {
    if (!yeniGorevMetni.trim()) {
      setGorevHatasi(
        'Önce görev metnini yazmalısın.',
      )

      return
    }

    try {
      setAnalizEdiliyor(true)

      setGorevHatasi('')
      setGorevMesaji('')
      setAiAnalizSonucu(null)

      const response =
        await api.post<AiAnalizSonucu>(
          '/Gorev/analiz',
          {
            metin:
              yeniGorevMetni,
          },
        )

      setAiAnalizSonucu(
        response.data,
      )
    } catch (error: any) {
      setGorevHatasi(
        error.response?.data?.mesaj ??
        'Görev analiz edilirken hata oluştu.',
      )
    } finally {
      setAnalizEdiliyor(false)
    }
  }

  const gorevOlustur = async () => {
    if (!aiAnalizSonucu) {
      setGorevHatasi(
        'Görevi kaydetmeden önce AI ile analiz etmelisin.',
      )

      return
    }

    if (!yeniGorevMetni.trim()) {
      setGorevHatasi(
        'Görev metni boş bırakılamaz.',
      )
      return
    }

    try {
      setGorevEkleniyor(true)
      setGorevHatasi('')
      setGorevMesaji('')

      const response =
        await api.post<Gorev>(
          '/Gorev',
          {
            metin:
              yeniGorevMetni,

            aciklama:
              yeniGorevAciklama.trim()
              || null,

            tekrarIzlensinMi:
              false,

            mekanKategorileri:
              aiAnalizSonucu
                .mekanKategorileri,

            aramaAnahtarKelimeleri:
              aiAnalizSonucu
                .aramaAnahtarKelimeleri,

            yaricapMetre:
              aiAnalizSonucu
                .yaricapMetre,

            aiOzeti:
              aiAnalizSonucu
                .ozet,

            guvenSkoru:
              aiAnalizSonucu
                .guvenSkoru,

            kullanilanAiModeli:
              aiAnalizSonucu
                .kullanilanModel,

            aciliyetDuzeyi:
              aiAnalizSonucu
                .aciliyetDuzeyi,
          },
        )

      setGorevler((onceki) => [
        response.data,
        ...onceki,
      ])

      setYeniGorevMetni('')
      setYeniGorevAciklama('')

      setGorevMesaji(
        'Görev başarıyla kaydedildi.',
      )
      setAiAnalizSonucu(null)

    } catch (error: any) {
      setGorevHatasi(
        error.response?.data?.mesaj ??
        'Görev oluşturulurken bir hata oluştu.',
      )
    } finally {
      setGorevEkleniyor(false)
    }
  }

  return (
    <Box>
      <Box sx={{ mb: 4 }}>
        <Typography
          variant="h4"
          sx={{
            fontWeight: 700,
            mb: 1,
          }}
        >
          Hoş geldin, {adSoyad}
        </Typography>

        <Typography color="text.secondary">
          Görevlerini ve konum tabanlı hatırlatmalarını buradan yönetebilirsin.
        </Typography>
      </Box>

      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: {
            xs: '1fr',
            md: 'repeat(2, 1fr)',
            lg: 'repeat(4, 1fr)',
          },
          gap: 3,
        }}
      >
        {kartlar.map((kart) => (
          <Paper
            key={kart.baslik}
            elevation={0}
            sx={{
              p: 3,
              borderRadius: 3,
              border: '1px solid #e5e7eb',
              transition: 'all 0.2s ease',

              '&:hover': {
                transform: 'translateY(-3px)',
                boxShadow:
                  '0 10px 25px rgba(15, 23, 42, 0.08)',
                borderColor: '#c7d2fe',
              },
            }}
          >
            <Box
              sx={{
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
              }}
            >
              <Box>
                <Typography
                  color="text.secondary"
                  sx={{ mb: 1 }}
                >
                  {kart.baslik}
                </Typography>

                <Typography
                  variant="h4"
                  sx={{
                    fontWeight: 700,
                  }}
                >
                  {kart.deger}
                </Typography>
              </Box>

              <Box
                sx={{
                  width: 48,
                  height: 48,
                  borderRadius: 2,
                  backgroundColor: '#eef2ff',
                  color: '#4f46e5',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                }}
              >
                {kart.ikon}
              </Box>
            </Box>
          </Paper>
        ))}
      </Box>

      <Paper
        elevation={0}
        sx={{
          mt: 4,
          p: {
            xs: 2.5,
            sm: 4,
          },
          borderRadius: 3,
          border: '1px solid #e5e7eb',
          boxShadow: '0 1px 2px rgba(15, 23, 42, 0.03)',
        }}
      >
        <Typography
          variant="h6"
          sx={{
            fontWeight: 700,
            mb: 1,
          }}
        >
          Yeni Görev
        </Typography>

        <Typography
          color="text.secondary"
          sx={{ mb: 3 }}
        >
          Yapman gereken işi doğal Türkçe ile yaz. GeoTask uygun mekan kategorisini otomatik belirleyecek.
        </Typography>

        {gorevHatasi && (
          <Alert
            severity="error"
            sx={{ mb: 2 }}
          >
            {gorevHatasi}
          </Alert>
        )}

        {gorevMesaji && (
          <Alert
            severity="success"
            sx={{ mb: 2 }}
          >
            {gorevMesaji}
          </Alert>
        )}

        <TextField
          fullWidth
          label="Görev"
          value={yeniGorevMetni}
          onChange={(e) => {
            setYeniGorevMetni(e.target.value)
            setAiAnalizSonucu(null)
          }}
          sx={{ mb: 2 }}
        />

        <TextField
          fullWidth
          label="Açıklama (isteğe bağlı)"
          value={yeniGorevAciklama}
          onChange={(e) =>
            setYeniGorevAciklama(
              e.target.value,
            )
          }
          multiline
          rows={2}
        />

        <Box
          sx={{
            display: 'flex',
            justifyContent: 'flex-end',
            mt: 2,
          }}
        >
          <Button
            variant="outlined"
            startIcon={
              !analizEdiliyor
                ? (
                  <PsychologyRoundedIcon />
                )
                : undefined
            }
            onClick={goreviAnalizEt}
            disabled={
              analizEdiliyor ||
              gorevEkleniyor
            }
            sx={{
              textTransform: 'none',
              px: 3,
            }}
          >
            {analizEdiliyor ? (
              <>
                <CircularProgress
                  size={20}
                  sx={{ mr: 1 }}
                />

                AI Analiz Ediyor...
              </>
            ) : (
              'AI ile Analiz Et'
            )}
          </Button>
        </Box>

        {aiAnalizSonucu && (
          <Paper
            elevation={0}
            sx={{
              mt: 3,
              p: 3,
              borderRadius: 3,
              backgroundColor: '#f8fafc',
              border: '1px solid #c7d2fe',
            }}
          >
            <Box
              sx={{
                display: 'flex',
                alignItems: 'center',
                gap: 1,
                mb: 2,
              }}
            >
              <PsychologyRoundedIcon
                sx={{
                  color: '#4f46e5',
                }}
              />

              <Typography
                sx={{
                  fontWeight: 700,
                }}
              >
                AI Analiz Sonucu
              </Typography>
            </Box>

            <Typography
              color="text.secondary"
              sx={{ mb: 2 }}
            >
              {aiAnalizSonucu.ozet}
            </Typography>

            <Box
              sx={{
                display: 'flex',
                flexWrap: 'wrap',
                gap: 1,
                mb: 2,
              }}
            >
              {aiAnalizSonucu
                .mekanKategorileri
                .map((kategori) => (
                  <Chip
                    key={kategori}
                    label={kategori}
                    color="primary"
                    variant="outlined"
                  />
                ))}
            </Box>

            <Typography>
              <strong>Model:</strong>{' '}
              {aiAnalizSonucu
                .kullanilanModel}
            </Typography>

            <Typography>
              <strong>Güven:</strong>{' '}
              {Math.round(
                aiAnalizSonucu
                  .guvenSkoru *
                100,
              )}
              %
            </Typography>

            <Typography>
              <strong>
                Önerilen yarıçap:
              </strong>{' '}
              {aiAnalizSonucu
                .yaricapMetre}{' '}
              metre
            </Typography>
          </Paper>
        )}

        <Box
          sx={{
            display: 'flex',
            justifyContent: 'flex-end',
            mt: 3,
          }}
        >
          <Button
            variant="contained"
            onClick={gorevOlustur}
            disabled={gorevEkleniyor ||
              !aiAnalizSonucu
            }
            sx={{
              px: 4,
              py: 1.2,
              textTransform: 'none',
            }}
          >
            {gorevEkleniyor ? (
              <CircularProgress
                size={22}
                color="inherit"
              />
            ) : (
              'Görevi Kaydet'
            )}
          </Button>
        </Box>
      </Paper>
    </Box>
  )
}

export default DashboardPage