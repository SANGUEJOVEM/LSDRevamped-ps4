#ifndef __gl2platform_h_
#define __gl2platform_h_

/* Platform-specific types and definitions for OpenGL ES 2.0 */

#if defined(_WIN32) || defined(__CYGWIN__)
#define GL_APICALL __declspec(dllimport)
#define GL_APIENTRY __stdcall
#elif defined(__GNUC__) && defined(__arm__) && defined(__SOFTFP__)
#define GL_APICALL
#define GL_APIENTRY __attribute__((pcs("aapcs")))
#elif defined(__GNUC__) && defined(__arm__)
#define GL_APICALL
#define GL_APIENTRY __attribute__((pcs("aapcs")))
#else
#define GL_APICALL
#define GL_APIENTRY
#endif

/* Define intptr_t and other types if needed */
#include <stddef.h>
#include <stdint.h>

/* Khronos types */
typedef int32_t GLfixed;
typedef int32_t GLint;
typedef int32_t GLsizei;
typedef int32_t GLenum;
typedef int32_t GLbitfield;
typedef uint8_t GLboolean;
typedef uint8_t GLubyte;
typedef int8_t GLbyte;
typedef int16_t GLshort;
typedef uint16_t GLushort;
typedef uint32_t GLuint;
typedef int32_t GLclampx;
typedef float GLfloat;
typedef float GLclampf;
typedef ptrdiff_t GLintptr;
typedef ptrdiff_t GLsizeiptr;
typedef double GLdouble;
typedef double GLclampd;

#endif /* __gl2platform_h_ */