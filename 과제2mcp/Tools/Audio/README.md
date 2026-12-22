# 망자의 종 음악과 효과음

장송기사의 네 음 **라–레–파–미**를 여섯 곡에서 악기와 박자를 바꿔 반복한다.
장면마다 고유한 소리를 음악에 함께 섞었다. 숲에서는 바람, 성당에서는 물방울,
왕성에서는 쇠사슬이 들린다. 엔딩의 첫 마디는 큰 종이 울릴 자리를 비워 두었다.

| 재생 키 | 장면 | 길이 |
| --- | --- | ---: |
| `title` | 타이틀 | 64초 |
| `forest` | 저주받은 숲 | 72초 |
| `tide` | 침몰한 왕국 | 75초 |
| `crown` | 붉은 달의 성 | 64초 |
| `boss` | 보스전 | 64초 |
| `ending` | 장송의 종 | 약 53초 |

## 출처와 재생

이 게임을 위해 직접 작성한 악보와 합성 코드로 6곡과 효과음 23개를 만들었다.
외부 음원, 녹음 샘플, 사운드폰트는 사용하지 않았다. 직접 작성한 작곡·합성
코드와 문서에는 저장소 루트의 [MIT-0 라이선스](../../../LICENSE)를 적용한다.

게임은 `Assets/Resources/Bell/Audio`의 완성된 클립을 불러온다. 배경음악은
48 kHz 스테레오 Ogg Vorbis로 저장하고 Unity에서 압축된 상태로 불러온다.
효과음은 48 kHz 모노 PCM WAV를 사용한다. 게임을 실행할 때 별도로 설치할
오디오 도구는 없다.

## 다시 합성하기

유니티 프로젝트 폴더에서 아래 명령으로 임시 폴더에 출력할 수 있다.
이 작업에는 Python 3.14, NumPy 2.x, libvorbis 인코더가 있는 FFmpeg가 필요하다.
실제 프로젝트에 반영하려면 `--out`과 그 경로를 생략한다. 해당 곡의 음원만
교체하고 Unity에서 사용하는 기존 파일 식별자는 유지한다.

```sh
python3 -B Tools/Audio/render.py --out Temp/AudioPreview
python3 -B Tools/Audio/render.py --out Temp/AudioPreview forest
python3 -B Tools/Audio/render.py --out Temp/AudioPreview fx
```

[`score.py`](score.py)에서 음과 박자를 정하고, [`synth.py`](synth.py)에서
종의 배음과 잔향, 악기 음색, 효과음을 합성한다. [`render.py`](render.py)는
음량을 맞추고 Unity에서 읽을 수 있도록 저장한다.

## 검사

FFprobe와 FFmpeg를 통해 실제 프로젝트에 포함된 소리를 다시 읽는다. 음원 길이와
채널 수, 반복 시 경계, 최대 진폭을 확인한다. 추가로 길이와 시작 시점이 다른
음을 겹쳐 놓고 앞뒤 경계를 넘어가는 잔향과 입력 크기에 따른 음량 변화를 검사한다.

```sh
python3 -B Tools/Audio/test_audio.py -v
```
