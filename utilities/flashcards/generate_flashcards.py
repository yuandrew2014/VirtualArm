import pandas as pd

df = pd.DataFrame()
amountQ = int(input("How many questions? "))
for x in range(amountQ):
    question = input(f"Question number {x + 1}: ").lower()
    answer = input(f"Answer to question number {x + 1}: ").lower()
    df.loc[len(df)] = [question, answer]

df.to_csv(r"C:\Users\yuand\VirtualArm\unity\virtualArm\Assets\Resources\questions.csv")