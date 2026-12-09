#ifndef __khrplatform_h_
#define __khrplatform_h_

/* Khronos platform types */

#if defined(_WIN32) || defined(__CYGWIN__)
#define KHR_API __declspec(dllimport)
#define KHR_APIENTRY __stdcall
#elif defined(__GNUC__) && defined(__arm__) && defined(__SOFTFP__)
#define KHR_API
#define KHR_APIENTRY __attribute__((pcs("aapcs")))
#elif defined(__GNUC__) && defined(__arm__)
#define KHR_API
#define KHR_APIENTRY __attribute__((pcs("aapcs")))
#else
#define KHR_API
#define KHR_APIENTRY
#endif

#include <stddef.h>
#include <stdint.h>

typedef int32_t khronos_int32_t;
typedef uint32_t khronos_uint32_t;
typedef int64_t khronos_int64_t;
typedef uint64_t khronos_uint64_t;
typedef int8_t khronos_int8_t;
typedef uint8_t khronos_uint8_t;
typedef int16_t khronos_int16_t;
typedef uint16_t khronos_uint16_t;

typedef int32_t khronos_intptr_t;
typedef uint32_t khronos_uintptr_t;
typedef int32_t khronos_ssize_t;
typedef uint32_t khronos_usize_t;

typedef float khronos_float_t;
typedef double khronos_time_ns_t;
typedef int32_t khronos_utime_nanoseconds_t;
typedef int32_t khronos_stime_nanoseconds_t;

#define KHRONOS_SUPPORT_INT64 1
#define KHRONOS_SUPPORT_FLOAT 1

#endif /* __khrplatform_h_ */