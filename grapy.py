import json
import matplotlib.pyplot as plt

# JSON 로드
with open("sati_simulation.json", "r", encoding="utf-8") as f:
    logs = json.load(f)

steps = list(range(len(logs)))

# 칠각지 요소별 배열 생성
factors = ["sati", "dhamma_vicaya", "viriya", "piti", "passaddhi", "samadhi", "upekkha"]
data = {factor: [] for factor in factors}

for log in logs:
    after = log["After"]["BojjhangaLevels"]
    for factor in factors:
        data[factor].append(after[factor])

# 그래프 그리기
plt.figure(figsize=(12, 6))

for factor in factors:
    plt.plot(steps, data[factor], label=factor)

plt.title("Bojjhanga Levels Over Simulation Steps")
plt.xlabel("Step")
plt.ylabel("Level")
plt.legend()
plt.grid(True)
plt.show()
