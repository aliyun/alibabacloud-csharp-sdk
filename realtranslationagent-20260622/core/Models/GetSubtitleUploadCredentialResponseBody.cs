// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RealTranslationAgent20260622.Models
{
    public class GetSubtitleUploadCredentialResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetSubtitleUploadCredentialResponseBodyData Data { get; set; }
        public class GetSubtitleUploadCredentialResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The folder.</para>
            /// </summary>
            [NameInMap("Dir")]
            [Validation(Required=false)]
            public string Dir { get; set; }

            /// <summary>
            /// <para>The expiration time in UNIX seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1798561480</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public long? ExpireTime { get; set; }

            /// <summary>
            /// <para>The upload endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://gtm-translate-service-prod.oss-cn-zhangjiakou.aliyuncs.com">https://gtm-translate-service-prod.oss-cn-zhangjiakou.aliyuncs.com</a></para>
            /// </summary>
            [NameInMap("Host")]
            [Validation(Required=false)]
            public string Host { get; set; }

            /// <summary>
            /// <para>The object key used for uploading.</para>
            /// </summary>
            [NameInMap("ObjectKey")]
            [Validation(Required=false)]
            public string ObjectKey { get; set; }

            /// <summary>
            /// <para>The credential scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>STS.jpiobVqGjSgca3as8LMSQspco/20261229/cn-zhangjiakou/oss/aliyun_v4_request</para>
            /// </summary>
            [NameInMap("OssCredential")]
            [Validation(Required=false)]
            public string OssCredential { get; set; }

            /// <summary>
            /// <para>The signature time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20261229T160940Z</para>
            /// </summary>
            [NameInMap("OssDate")]
            [Validation(Required=false)]
            public string OssDate { get; set; }

            /// <summary>
            /// <para>The signature version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS4-HMAC-SHA256</para>
            /// </summary>
            [NameInMap("OssSignatureVersion")]
            [Validation(Required=false)]
            public string OssSignatureVersion { get; set; }

            /// <summary>
            /// <para>The upload policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJleHBpcmF0aW9uIjoiMjAyNi0xMi0yOVQxNjoyNDo0MC43MzRaIiwiY29uZGl0aW9ucyI6W3siYnVja2V0IjoiZ3RtLXRyYW5zbGF0ZS1zZXJ2aWNlLXByb2QifSx7Ingtb3NzLXNpZ25hdHVyZS12ZXJzaW9uIjoiT1NTNC1ITUFDLVNIQTI1NiJ9LHsieC1vc3MtY3JlZGVudGlhbCI6IlNUUy5qcGlvYlZxR2pTZ2NhM2FzOExNU1FzcGNvLzIwMjYxMjI5L2NuLXpoYW5namlha291L29zcy9hbGl5dW5fdjRfcmVxdWVzdCJ9LHsieC1vc3MtZGF0ZSI6IjIwMjYxMjI5VDE2MDk0MFoifSx7Ingtb3NzLXNlY3VyaXR5LXRva2VuIjoiQ0FJUzRBSjFxNkZ0NUIyeWZTaklpN1BjSk5qaW5KaEw1S1dJWXhYUWx6Z1pRZHg5bkxYSWpUejJJSGhNZjNGdEF1d2Z0L1UwbVdGVzdmb1NscnA2U0p0SVhsZUNadEY5NG94TjloMmdiNGZiNHpaa05uWEExTS9MSTNPYUxqS205dTJ3Q3J5TFliR3dVL09wYkUrKzVVMFg2TERtZERLa2NrVzRPSm1TOC9CT1pjZ1dXUS9LQmxndlJxMGhSRzFZcGRRZEtHSGFPTnUwTHhmdW1SQ3dOa2R6dlJkbWdtNE5nc2JXZ08va3MwT0MxQUNubXJkTS9kdXBlc0wwTVBNQlpza3ZENDJIdThWdGJiZkUzU0pxN0J4SHlieDdscVFzKzAyYzVvbkdXd1FLdjB6ZllyR0pvNE0wY0Y5akxxY21IdXRZdHZINmp2bHhwdUdXakludDFSZEdNS1JIWGo3WUFaeTYzZERZQ0hSdG0yZWN0MTJSMFIzdXBUUHZYdkdkMjJ0TUNmbnJLSnJJOTRkdkFHdlJHTTRSTzlETHE1NVdHZUZicnoycFAweXZ1ay9Zbi9TN0FTdUdFL1FFU1RhaFBUdjd0UVJjRHZzV0N5V01YOEVnQWZhK0dzZHVHb0FCckFQU21uNmM2Uzk3TlU4N3NVT0ZyVkUxYWxjZGpOdUhZQXAxUlpQeWg2YU11QnViaGlrQ0JFQVhFZndMakw2U0RLMXE4ZkZxSmx5VjVFOU5tV0RaY09ZVGZCMVhQNWZqcFdUNWVjRjkrZktva21JdFZGQlRvK2NZS0xBVHZ6ZTdpMEhNbkhwa0JIT2RxcUp5M3BqbW1Kd3RmOU4zdzZHMkJobUlocEZZZXRjZ0FBPT0ifSxbImNvbnRlbnQtbGVuZ3RoLXJhbmdlIiwxLDIwOTcxNTJdLFsiZXEiLCIkc3VjY2Vzc19hY3Rpb25fc3RhdHVzIiwiMjAwIl0sWyJlcSIsIiRrZXkiLCJ2aWRlby10cmFuc2xhdGUvY3VzdG9tLXN1YnRpdGxlLzY4NjQ1L3VwbG9hZC9zdWJ0aXRsZS5zcnQi****</para>
            /// </summary>
            [NameInMap("Policy")]
            [Validation(Required=false)]
            public string Policy { get; set; }

            /// <summary>
            /// <para>The security token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CAIS4AJ1q6Ft5B2yfSjIi7PcJNjinJhL5KWIYxXQlzgZQdx9nLXIjTz2IHhMf3FtAuwft/U0mWFW7foSlrp6SJtIXleCZtF94oxN9h2gb4fb4zZkNnXA1M/LI3OaLjKm9u2wCryLYbGwU/OpbE++5U0X6LDmdDKkckW4OJmS8/BOZcgWWQ/KBlgvRq0hRG1YpdQdKGHaONu0LxfumRCwNkdzvRdmgm4NgsbWgO/ks0OC1ACnmrdM/dupesL0MPMBZskvD42Hu8VtbbfE3SJq7BxHybx7lqQs+02c5onGWwQKv0zfYrGJo4M0cF9jLqcmHutYtvH6jvlxpuGWjInt1RdGMKRHXj7YAZy63dDYCHRtm2ect12R0R3upTPvXvGd22tMCfnrKJrI94dvAGvRGM4RO9DLq55WGeFbrz2pP0yvuk/Yn/S7ASuGE/QESTahPTv7tQRcDvsWCyWMX8EgAfa+GsduGoABrAPSmn6c6S97NU87sUOFrVE1alcdjNuHYAp1RZPyh6aMuBubhikCBEAXEfwLjL6SDK1q8fFqJlyV5E9NmWDZcOYTfB1XP5fjpWT5ecF9+fKokmItVFBTo+cYKLATvze7i0HMnHpkBHOdqqJy3pjmmJwtf9N3w6G2BhmIhpFYetcg****</para>
            /// </summary>
            [NameInMap("SecurityToken")]
            [Validation(Required=false)]
            public string SecurityToken { get; set; }

            /// <summary>
            /// <para>The signature.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4f43116fdd823b46f3f9972d2c448f87bbb61f8ed186897aaf737af38df4****</para>
            /// </summary>
            [NameInMap("Signature")]
            [Validation(Required=false)]
            public string Signature { get; set; }

        }

        /// <summary>
        /// <para>The return message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9F80A58B-DFBA-55A1-B9D2-819B32904127</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
