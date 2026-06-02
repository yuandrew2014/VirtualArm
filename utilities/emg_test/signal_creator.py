import numpy as np
import matplotlib.pyplot as plt
import pandas as pd
import scipy as sc

'''
represents 5 gestures with 8 channels each
'''
gestures = {"fist" : [0.8, 0.7, 0.05, 0.3, 0.2, 0.1, 0.2, 0.15], 
            "rest" : [0.03, 0.02, 0.01, 0.03, 0.04, 0.01, 0.03, 0.01], 
            "pinky" : [0.01, 0.04, 0.03, 0.23, 0.58, 0.92, 0.48, 0.23], 
            "point" : [0.03, 0.5, 0.06, 0.8, 0.3, 0.24, 0.23, 0.91], 
            "spread" : [0.9, 0.02, 0.03, 0.5, 0.87, 0.32, 0.01, 0.42]}

'''
generates noise
'''
def noise_generation(samples): 
    return np.random.randn(samples)

'''
creates an envelope based on a sin wave 
'''
def envelope_generation(samples, amplitude):
    x = np.linspace(0, np.pi, samples)
    x = np.sin(x)
    x *= amplitude
    return x

'''
creates spikes that follow the envelope
'''
def spike_generation(n_motor_units, amplitude, envelope, sampling_rate):
    rng = np.random.default_rng()
    spikes = np.zeros(len(envelope))
    for i in range(n_motor_units):
        x = np.linspace(0, len(envelope), int(rng.integers(8, 25)*(len(envelope)/sampling_rate)))
        for z in x:
            locshift = int(rng.integers(-5, 5)+z)
            if (0 < locshift < len(envelope)):
                spikes[locshift] = 1 * envelope[locshift] * amplitude
            else:
                continue
    return spikes

'''
adds noise, envelope, and spikes
'''
def assembler(n_samples, amplitude, sampling_rate, n_motor_units):
    noise = noise_generation(n_samples)
    envelope = envelope_generation(n_samples, amplitude)
    spikes = spike_generation(n_motor_units, amplitude, envelope, sampling_rate)
    return noise + spikes + envelope

'''
creates an assemble based on the signature of the gesture
'''
def create_gesture(gesture, n_samples, sampling_rate, n_motor_units):
    x = []
    for i in gestures.get(gesture):
        x.append(assembler(n_samples, i, sampling_rate, n_motor_units))
    return np.array(x)

'''
data looks like 200 samples times 8 channels flatenned into the rows and columns is 5 gestures times 400
'''
def create_data(n_samples, sampling_rate, n_motor_units):
    labelarray = []
    samplearray = []
    for gesture in gestures:
        for i in range(400):
            samplearray.append(create_gesture(gesture, n_samples, sampling_rate, n_motor_units).flatten())
            labelarray.append(gesture)
    df = pd.DataFrame(samplearray)
    df["label"] = labelarray
    df = df.sample(frac = 1).reset_index(drop = True)
    df.to_csv(r"C:\Users\yuand\VirtualArm\data\test_emg.csv")
    

create_data(200, 1000, 10)


