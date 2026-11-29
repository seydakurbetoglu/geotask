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

import LocationOnRoundedIcon from '@mui/icons-material/LocationOnRounded'

import api from '../api/api'

import type { KonumKontrolResponse } from '../types/konum'
type KonumKontrolPageProps = {
    kontrolSonrasiYenile: () => Promise<void>
}

function KonumKontrolPage({
    kontrolSonrasiYenile,
}: KonumKontrolPageProps) {
    const [enlem, setEnlem] = useState('41.0082')
    const [boylam, setBoylam] = useState('28.9784')
    const [hassasiyet, setHassasiyet] = useState('15')
    const [kontrolMesaji, setKontrolMesaji] =
        useState('')

    const [sonuc, setSonuc] =
        useState<KonumKontrolResponse | null>(null)

    const [yukleniyor, setYukleniyor] = useState(false)
    const [hata, setHata] = useState('')

    const mevcutKonumuAl = () => {
        if (!navigator.geolocation) {
            setHata('Tarayıcın konum özelliğini desteklemiyor.')
            return
        }

        setHata('')

        navigator.geolocation.getCurrentPosition(
            (position) => {
                setEnlem(
                    position.coords.latitude.toString(),
                )

                setBoylam(
                    position.coords.longitude.toString(),
                )

                setHassasiyet(
                    Math.round(
                        position.coords.accuracy,
                    ).toString(),
                )
            },
            () => {
                setHata(
                    'Konum alınamadı. Tarayıcıdan konum izni verdiğinden emin ol.',
                )
            },
            {
                enableHighAccuracy: true,
                timeout: 10000,
            },
        )
    }

    const konumKontrolEt = async () => {
        setKontrolMesaji('')
        const enlemDegeri = Number(enlem)
        const boylamDegeri = Number(boylam)
        const hassasiyetDegeri = Number(hassasiyet)

        if (
            Number.isNaN(enlemDegeri) ||
            Number.isNaN(boylamDegeri) ||
            Number.isNaN(hassasiyetDegeri)
        ) {
            setHata('Konum bilgilerini doğru formatta gir.')
            return
        }

        try {
            setYukleniyor(true)
            setHata('')
            setSonuc(null)

            const response =
                await api.post<KonumKontrolResponse>(
                    '/Konum/kontrol',
                    {
                        enlem: enlemDegeri,
                        boylam: boylamDegeri,
                        hassasiyet: hassasiyetDegeri,
                    },
                )

            setSonuc(response.data)

            const bildirimSayisi =
                response.data.tetiklenenBildirimler.length

            if (bildirimSayisi > 0) {
                setKontrolMesaji(
                    `Konum kontrolü tamamlandı. ${bildirimSayisi} yeni bildirim oluşturuldu.`,
                )
            } else if (
                response.data.eslesenMekanSayisi > 0
            ) {
                setKontrolMesaji(
                    'Konum kontrolü tamamlandı. Yakında uygun mekan bulundu ancak bu görev için yakın zamanda bildirim gönderildiği için yeni bildirim oluşturulmadı.',
                )
            } else {
                setKontrolMesaji(
                    'Konum kontrolü tamamlandı ancak 3 km içinde uygun mekan bulunamadı.',
                )
            }

            await kontrolSonrasiYenile()
        }
        catch (error: any) {
            const mesaj =
                error.response?.data?.mesaj ??
                'Konum kontrolü sırasında bir hata oluştu.'

            setHata(mesaj)
        } finally {
            setYukleniyor(false)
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
                Konum Kontrol
            </Typography>

            <Typography
                color="text.secondary"
                sx={{ mb: 4 }}
            >
                Girilen konuma göre aktif görevlerin için yakındaki uygun
                mekanları kontrol et.
            </Typography>

            <Paper
                elevation={0}
                sx={{
                    p: 4,
                    borderRadius: 3,
                    border: '1px solid #e5e7eb',
                }}
            >
                {hata && (
                    <Alert
                        severity="error"
                        sx={{ mb: 3 }}
                    >
                        {hata}
                    </Alert>
                )}
                {kontrolMesaji && (
                    <Alert
                        severity={
                            sonuc &&
                                sonuc.tetiklenenBildirimler.length > 0
                                ? 'success'
                                : 'info'
                        }
                        sx={{ mb: 3 }}
                    >
                        {kontrolMesaji}
                    </Alert>
                )}

                <Box
                    sx={{
                        display: 'grid',
                        gridTemplateColumns: {
                            xs: '1fr',
                            md: 'repeat(3, 1fr)',
                        },
                        gap: 2,
                    }}
                >
                    <TextField
                        label="Enlem"
                        value={enlem}
                        onChange={(e) =>
                            setEnlem(e.target.value)
                        }
                    />

                    <TextField
                        label="Boylam"
                        value={boylam}
                        onChange={(e) =>
                            setBoylam(e.target.value)
                        }
                    />

                    <TextField
                        label="Hassasiyet (metre)"
                        value={hassasiyet}
                        onChange={(e) =>
                            setHassasiyet(e.target.value)
                        }
                    />
                </Box>

                <Box
                    sx={{
                        display: 'flex',
                        justifyContent: 'flex-end',
                        gap: 2,
                        mt: 3,
                    }}
                >
                    <Button
                        variant="outlined"
                        startIcon={<LocationOnRoundedIcon />}
                        onClick={mevcutKonumuAl}
                        sx={{
                            px: 3,
                            py: 1.2,
                            textTransform: 'none',
                            fontWeight: 600,
                        }}
                    >
                        Mevcut Konumumu Kullan
                    </Button>

                    <Button
                        variant="contained"
                        startIcon={
                            !yukleniyor
                                ? <LocationOnRoundedIcon />
                                : undefined
                        }
                        disabled={yukleniyor}
                        onClick={konumKontrolEt}
                        sx={{
                            px: 4,
                            py: 1.2,
                            textTransform: 'none',
                            fontWeight: 600,
                        }}
                    >
                        {yukleniyor ? (
                            <>
                                <CircularProgress
                                    size={20}
                                    color="inherit"
                                    sx={{ mr: 1 }}
                                />
                                Kontrol Ediliyor...
                            </>
                        ) : (
                            'Konumu Kontrol Et'
                        )}
                    </Button>
                </Box>
            </Paper>

            {sonuc && (
                <Box
                    sx={{
                        display: 'grid',
                        gridTemplateColumns: {
                            xs: '1fr',
                            md: 'repeat(3, 1fr)',
                        },
                        gap: 3,
                        mt: 4,
                    }}
                >
                    <Paper
                        elevation={0}
                        sx={{
                            p: 3,
                            borderRadius: 3,
                            border: '1px solid #e5e7eb',
                        }}
                    >
                        <Typography color="text.secondary">
                            Kontrol Edilen Görev
                        </Typography>

                        <Typography
                            variant="h4"
                            sx={{ fontWeight: 700 }}
                        >
                            {sonuc.kontrolEdilenGorevSayisi}
                        </Typography>
                    </Paper>

                    <Paper
                        elevation={0}
                        sx={{
                            p: 3,
                            borderRadius: 3,
                            border: '1px solid #e5e7eb',
                        }}
                    >
                        <Typography color="text.secondary">
                            Eşleşen Mekan
                        </Typography>

                        <Typography
                            variant="h4"
                            sx={{ fontWeight: 700 }}
                        >
                            {sonuc.eslesenMekanSayisi}
                        </Typography>
                    </Paper>

                    <Paper
                        elevation={0}
                        sx={{
                            p: 3,
                            borderRadius: 3,
                            border: '1px solid #e5e7eb',
                        }}
                    >
                        <Typography color="text.secondary">
                            Tetiklenen Bildirim
                        </Typography>

                        <Typography
                            variant="h4"
                            sx={{ fontWeight: 700 }}
                        >
                            {sonuc.tetiklenenBildirimler.length}
                        </Typography>
                    </Paper>
                </Box>
            )}
            {sonuc &&
                sonuc.tetiklenenBildirimler.length > 0 && (
                    <Paper
                        elevation={0}
                        sx={{
                            mt: 3,
                            p: 3,
                            borderRadius: 3,
                            border: '1px solid #e5e7eb',
                        }}
                    >
                        <Typography
                            variant="h6"
                            sx={{
                                fontWeight: 700,
                                mb: 2,
                            }}
                        >
                            Tetiklenen Bildirimler
                        </Typography>

                        <Box
                            sx={{
                                display: 'flex',
                                flexDirection: 'column',
                                gap: 1.5,
                            }}
                        >
                            {sonuc.tetiklenenBildirimler.map(
                                (bildirim, index) => (
                                    <Box
                                        key={bildirim.id ?? index}
                                        sx={{
                                            p: 2,
                                            borderRadius: 2,
                                            backgroundColor: '#f8fafc',
                                            border: '1px solid #e5e7eb',
                                        }}
                                    >
                                        <Typography>
                                            {bildirim.mesaj ??
                                                'Yeni bir bildirim tetiklendi.'}
                                        </Typography>
                                    </Box>
                                ),
                            )}
                        </Box>
                    </Paper>
                )}
        </Box>
    )
}

export default KonumKontrolPage