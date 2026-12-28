# Chat System

A system to recreate a chat conversation like a messaging app: the messages of one participant on the left and the messages of another one (or the player) on the right. It is modular: it needs no other system and it does not depend on a specific game.

| Script | What it does |
|---|---|
| `ChatController` | Plays conversations: typing indicator, bubbles, scroll and waiting for the player when needed. |
| `ChatConversation` | Asset with the list of messages of a conversation. |
| `ChatMessage` | One message: participant, text, mode and typing delay. |
| `ChatParticipant` | Asset with the name, side (left or right) and prefabs of someone who talks. |
| `ChatBubble` | Component of the bubble prefab. It grows with the text and can work as a button. |
| `LeftElidedText` | Text that, when it does not fit, cuts the beginning and shows the end, like the message field of a chat app. |

## Message modes

- **Automatic**: the typing indicator of the participant is shown for a moment and then the message appears.
- **Reply**: the message appears as a button and the chat waits until the player presses it (for example to choose to answer).
- **TypedByPlayer**: the player writes the message by pressing the **type action** (each press types `Characters Per Press` letters, which are shown in the compose text). When it is complete, it is sent.

## Setup

1. Create a canvas with a `ScrollRect` (optional) and a content object with a **Vertical Layout Group** (`Control Child Size`: Width and Height, `Child Force Expand`: Width) and a **Content Size Fitter** (Vertical Fit: Preferred Size). This is the `Content` of the `ChatController`.
2. Create a **bubble prefab**: a root object with an `Image`, a `Horizontal Layout Group` (with the padding of the bubble), a `Layout Element` and the `ChatBubble` component. Add a `TextMeshPro - Text (UI)` as a child and assign it to `Label`. For Reply messages, add a `Button` to the root and assign it too.
3. Optional: create a **typing indicator prefab** (for example, three animated dots).
4. Create a `ChatParticipant` asset for each person (`Create > Scriptable Objects > Chat Participant`): choose the side, the bubble prefab and the typing indicator.
5. Create a `ChatConversation` asset and add its messages.
6. Add a `ChatController` to the canvas, assign the content and call `Play(conversation)` from code or from a UnityEvent.

```csharp
chatController.Play(conversation);
chatController.ConversationEnded += OnConversationEnded;
```

If you use TypedByPlayer messages, create a text with `LeftElidedText` (set `Wrapping` to Disabled and `Overflow` to Overflow in its TextMeshPro) and assign it to `Compose Text`. Assign the **type action** from your own Input Actions asset (it needs the **New Input System**). The action is enabled by the controller but never disabled, because it can be shared with other scripts.

## Notes

- If `Play` is called while a conversation is playing, the new one is queued and starts when the current one ends. `Stop()` cancels everything and `Clear()` removes the messages.
- Feedback such as sounds or a shake is not included: use `On Message Shown` and `On Character Typed` (UnityEvents) or the C# events `MessageShown` and `ConversationEnded`.
- A `TypedByPlayer` message is sent as soon as its last letter is typed.
