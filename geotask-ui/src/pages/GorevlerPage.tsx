import {
  Box,
  Button,
  Chip,
  Paper,
  Typography,
} from '@mui/material'

import api from '../api/api'
import type { Gorev } from '../types/gorev'

type GorevlerPageProps = {
  gorevler: Gorev[]

  setGorevler: React.Dispatch<
    React.SetStateAction<Gorev[]>
  >
}

function GorevlerPage({
  gorevler,
  setGorevler,
}: GorevlerPageProps) {
  const durumBilgisi = (durum: number) => {
    switch (durum) {
      case 0:
        return {
          yazi: 'Beklemede',
          renk: 'default' as const,
        }

      case 1:
        return {
          yazi: 'Aktif',
          renk: 'primary' as const,
        }

      case 2:
        return {
          yazi: 'Tetiklendi',
          renk: 'warning' as const,
        }

      case 3:
        return {
          yazi: 'Tamamlandı',
          renk: 'success' as const,
        }

      case 4:
        return {
          yazi: 'İptal',
          renk: 'error' as const,
        }

      default:
        return {
          yazi: 'Bilinmiyor',
          renk: 'default' as const,
        }
    }
  }

  const gorevTamamla = async (
    id: string,
  ) => {
    try {
      await api.put(
        `/Gorev/${id}/tamamla`,
      )

      setGorevler((onceki) =>
        onceki.map((gorev) =>
          gorev.id === id
            ? {
                ...gorev,
                durum: 3,
                tamamlanmaTarihi:
                  new Date().toISOString(),
              }
            : gorev,
        ),
      )
    } catch (error) {
      console.error(
        'Görev tamamlanamadı:',
        error,
      )
    }
  }

  const gorevIptalEt = async (
    id: string,
  ) => {
    try {
      await api.put(
        `/Gorev/${id}/iptal`,
      )

      setGorevler((onceki) =>
        onceki.map((gorev) =>
          gorev.id === id
            ? {
                ...gorev,
                durum: 4,
                iptalTarihi:
                  new Date().toISOString(),
              }
            : gorev,
        ),
      )
    } catch (error) {
      console.error(
        'Görev iptal edilemedi:',
        error,
      )
    }
  }

  return (
    <Box>
      <Typography
        variant="h4"
        sx={{
          fontWeight: 700,
          mb: 1,
        }}
      >
        Görevler
      </Typography>

      <Typography
        color="text.secondary"
        sx={{ mb: 4 }}
      >
        Oluşturduğun tüm görevleri buradan görüntüleyebilir ve yönetebilirsin.
      </Typography>

      {gorevler.length === 0 ? (
        <Paper
          elevation={0}
          sx={{
            p: 4,
            borderRadius: 3,
            border:
              '1px solid #e5e7eb',
          }}
        >
          <Typography color="text.secondary">
            Henüz görev bulunmuyor.
          </Typography>
        </Paper>
      ) : (
        <Box
          sx={{
            display: 'flex',
            flexDirection: 'column',
            gap: 2,
          }}
        >
          {gorevler.map((gorev) => {
            const durum =
              durumBilgisi(gorev.durum)

            return (
              <Paper
                key={gorev.id}
                elevation={0}
                sx={{
                  p: 3,
                  borderRadius: 3,
                  border:
                    '1px solid #e5e7eb',
                }}
              >
                <Box
                  sx={{
                    display: 'flex',
                    justifyContent:
                      'space-between',
                    gap: 3,
                    alignItems:
                      'flex-start',
                  }}
                >
                  <Box sx={{ flexGrow: 1 }}>
                    <Typography
                      sx={{
                        fontWeight: 700,
                        fontSize: 18,
                        mb: 1,
                      }}
                    >
                      {gorev.metin}
                    </Typography>

                    {gorev.aciklama && (
                      <Typography
                        color="text.secondary"
                        sx={{ mb: 2 }}
                      >
                        {gorev.aciklama}
                      </Typography>
                    )}

                    <Chip
                      label={durum.yazi}
                      color={durum.renk}
                      size="small"
                      sx={{
                        fontWeight: 600,
                        mb: 2,
                      }}
                    />

                    <Typography
                      sx={{
                        fontSize: 14,
                        color: '#6b7280',
                      }}
                    >
                      Oluşturulma:{' '}
                      {new Date(
                        gorev.olusturmaTarihi,
                      ).toLocaleString(
                        'tr-TR',
                      )}
                    </Typography>
                  </Box>

                  {(gorev.durum === 1 ||
                    gorev.durum === 2) && (
                    <Box
                      sx={{
                        display: 'flex',
                        gap: 1,
                        flexWrap: 'wrap',
                      }}
                    >
                      <Button
                        variant="outlined"
                        color="success"
                        size="small"
                        onClick={() =>
                          gorevTamamla(
                            gorev.id,
                          )
                        }
                        sx={{
                          textTransform:
                            'none',
                        }}
                      >
                        Tamamla
                      </Button>

                      <Button
                        variant="outlined"
                        color="error"
                        size="small"
                        onClick={() =>
                          gorevIptalEt(
                            gorev.id,
                          )
                        }
                        sx={{
                          textTransform:
                            'none',
                        }}
                      >
                        İptal
                      </Button>
                    </Box>
                  )}
                </Box>
              </Paper>
            )
          })}
        </Box>
      )}
    </Box>
  )
}

export default GorevlerPage