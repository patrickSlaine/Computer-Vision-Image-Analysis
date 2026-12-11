# Image Analysis and Caption Generation AI Project

## Purpose
1. Build experience integrating with AI Models.
2. Document lessons learned. How do different types of AI suit by use case? What are the pro's and con's?
3. The best fit will be used for caption generation within my Website for Image Caption Generation for my various blogs and image stores.

## My Use Case
Caption generation for a large gallery of my images. The caption's must include detailed outline of the image.
- Where is it taken?
- What is happening in the picture?
- Must be written in conversational english


# Approaches

## Computer Vision

### Chosen Technology / Product
**Azure Vision Image Analysis 4.0**

#### Why was this chosen?

Firstly, All of my cloud resources are deployed in Azure. It is the most straightforward approach to keep my resources centralised.
Secondly, Image Analysis 4.0 uses the **Florence foundation model** which is the AI engine which drives Azure Image Analysis. 
It supports Dense Captioning and Tagging which could be used to generate reliable captions.
Being a **discrimative** model, it is capable of identifying objects and specifying its level of certainty.


#### Advantages
1. Accurate at identifying objects like "person", "building" or "dog".
2. Would be great for a use-case where I planned to store tags in a database in order to query the database to find specific pictures.

## Disadvantages
1. For my use-case, a matter of fact caption like "person standing in front of a building" is a poor caption. It provides a short one sentence output, hardly good enough for a blog image. **Poor Contextual Depth**
2. It Computer Vision product only scans the image itself. It doesn't take into account the images metadata or a prompt from the user. This is important **contextual information** which would greatly improve the prompt.

## Multi Modal LLM 

### Chosen Technology / Product
Generative Vision-Language Models
1. Ollama (Self Hosted Model) for Local Testing
2. Microsoft Foundry for access to loads of models.
