/* orbisGl - OpenGL ES 2 compatibility layer for PS4 OpenOrbis (Piglet) */
#ifndef ORBIS_GL_H
#define ORBIS_GL_H

#include <GLES2/gl2.h>
#include <GLES2/gl2ext.h>
#include <orbis/video_out.h>

#ifdef __cplusplus
extern "C" {
#endif

int orbisGlInit(uint32_t width, uint32_t height);
void orbisGlSwapBuffers(int vsync);
void orbisGlShutdown(void);
GLuint orbisGlGetFramebuffer(void);
void orbisGlGetFramebufferSize(int *width, int *height);
void orbisGlSetVideoHandle(OrbisVideoOutHandle handle, OrbisVideoOutBuffer *buffers, int count);

#ifdef __cplusplus
}
#endif

#endif /* ORBIS_GL_H */