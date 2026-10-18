using TetrisSquared.UI;

namespace TetrisSquared.controller;


public enum Options_e
{
    Single_Texture,
    Multi_Textures,
    Sound,
    Single_Character,
    Multi_Characters,
    Single_Color_Texture,
    Multi_Colors_Texture,
    Single_Color_Characture,
    Multi_Colors_Charactures,
}
public enum Actions_e
{
    setTextureFromPath, // an absolute path to the texture file
    setTextureFromPixelMap, // a string object representing the color data, always 1:1 pixel per character 4 bits per color 4 color channels RGBA
    PlaceTextureFloat, // location 0->1 float left->right, top->bottom
    PlaceTextureByte, // location 0->255 int left->right, top->bottom
    switchTexture, // set the current texture to a different one
    TextureSizeFloat, // set the current texture scale using float values 0->1 left->right, top->bottom
    TextureSizeByte, // set the current texture scale using byte values 0->255 left->right, top->bottom
    playSoundFromPath, // an absolute path to the sound file
    solidColor, // set the current texture to a solid color
    solidColorSwap, // swap the current texture to a solid color
    placeCharacter, // place a character on the screen
    characterSizeFloat, // set the current character scale using float values 0->1 left->right, top->bottom
    characterSizeByte, // set the current character scale using byte values 0->255 left->right, top->bottom
    characterColorByte, // set the current character color using byte values 0->255 for RGBA
    characterColorByteSwap, // set the current character color using byte values 0->255 for RGBA
}
public class Options(Options_e[]? required = null, Options_e[]? supported = null)
{
    public static Dictionary<Options_e, Actions_e[]> supportedActionsMap = new Dictionary<Options_e, Actions_e[]>
    {
        {
            Options_e.Single_Texture, new Actions_e[]
            {
                Actions_e.setTextureFromPath, Actions_e.setTextureFromPixelMap,
                Actions_e.TextureSizeFloat  , Actions_e.TextureSizeByte       ,
                Actions_e.PlaceTextureByte  , Actions_e.PlaceTextureFloat
            }
        },
        {
            Options_e.Multi_Textures, new Actions_e[]
            {
                Actions_e.setTextureFromPath, Actions_e.setTextureFromPixelMap,
                Actions_e.TextureSizeFloat  , Actions_e.TextureSizeByte,
                Actions_e.PlaceTextureByte  , Actions_e.PlaceTextureFloat,
                Actions_e.switchTexture,
            }
        },
        {
            Options_e.Sound, new Actions_e[] {
                Actions_e.playSoundFromPath
            }
        },
        {
            Options_e.Single_Character, new Actions_e[] {
                Actions_e.placeCharacter    , Actions_e.characterColorByte
            }
        },
        {
            Options_e.Multi_Characters, new Actions_e[] {
                Actions_e.placeCharacter    , Actions_e.characterSizeFloat,
                Actions_e.characterSizeByte , Actions_e.characterColorByte
            }
        },
        {
            Options_e.Single_Color_Texture, new Actions_e[] {
                Actions_e.solidColor
            }
        },
        {
            Options_e.Multi_Colors_Texture, new Actions_e[] {
                Actions_e.solidColorSwap
            }
        },
        {
            Options_e.Single_Color_Characture, new Actions_e[] {
                Actions_e.characterColorByte
            }
        },
        {
            Options_e.Multi_Colors_Charactures, new Actions_e[] {
                Actions_e.characterColorByte, Actions_e.characterColorByteSwap
            }
        }
    };
    public readonly Options_e[] required = required ?? [];
    public readonly Options_e[] supported = supported ?? [];
    static public bool AreCompatible(Options a, Options b)
    {
        foreach (var option in a.required)
        {
            if (!b.supported.Contains(option))
            {
                return false;
            }
        }
        foreach (var option in b.required)
        {
            if (!a.supported.Contains(option))
            {
                return false;
            }
        }
        return true;
    }
}