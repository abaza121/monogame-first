using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;

namespace FirstProject;

public class Game1 : Core
{
    Texture2D _texture;
    public Game1() : base("First MonoGame Project", 1280, 720, false)
    {
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        // TODO: use this.Content to load your game content here
        _texture = Content.Load<Texture2D>("images/Test");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        // Begin the sprite batch to prepare for rendering.
        SpriteBatch.Begin();

        // Draw the logo texture
        // SpriteBatch.Draw(_texture, new Vector2(GraphicsDevice.ScissorRectangle.Width * 0.5f, GraphicsDevice.ScissorRectangle.Height * 0.5f), Color.White);

        SpriteBatch.Draw(texture: _texture,
                         sourceRectangle: null,
                         position: new Vector2(GraphicsDevice.ScissorRectangle.Width * 0.5f, GraphicsDevice.ScissorRectangle.Height * 0.5f),
                         color: Color.White,
                         rotation: 0f,
                         scale: 1f,
                         effects: SpriteEffects.FlipHorizontally,
                         layerDepth: 0f,
                         origin: new Vector2(_texture.Width * 0.5f, _texture.Height * 0.5f));

        // Always end the sprite batch when finished.
        SpriteBatch.End();

        base.Draw(gameTime);
    }
}
