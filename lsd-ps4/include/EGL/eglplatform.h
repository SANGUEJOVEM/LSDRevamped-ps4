#ifndef __eglplatform_h_
#define __eglplatform_h_

/* Platform-specific types and definitions for EGL */

#include <stddef.h>
#include <stdint.h>

/* Macros used in EGL function prototype declarations. */
#if defined(_WIN32) || defined(__CYGWIN__)
#define EGLAPI __declspec(dllimport)
#define EGLAPIENTRY __stdcall
#elif defined(__GNUC__) && defined(__arm__) && defined(__SOFTFP__)
#define EGLAPI
#define EGLAPIENTRY __attribute__((pcs("aapcs")))
#elif defined(__GNUC__) && defined(__arm__)
#define EGLAPI
#define EGLAPIENTRY __attribute__((pcs("aapcs")))
#else
#define EGLAPI
#define EGLAPIENTRY
#endif

/* Types */
typedef int32_t EGLint;
typedef uint32_t EGLBoolean;
typedef uint32_t EGLenum;
typedef void *EGLConfig;
typedef void *EGLContext;
typedef void *EGLDisplay;
typedef void *EGLSurface;
typedef void *EGLClientBuffer;
typedef void *EGLSync;
typedef void *EGLImage;
typedef void *EGLNativeDisplayType;
typedef void *EGLNativeWindowType;
typedef void *EGLNativePixmapType;

#if defined(_WIN64) || defined(__LP64__)
typedef int64_t EGLAttrib;
#else
typedef int32_t EGLAttrib;
#endif

typedef int64_t EGLTime;
typedef int32_t EGLenum;
typedef int32_t EGLint;
typedef int32_t EGLBoolean;

#endif /* __eglplatform_h_ */