// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RealTranslationAgent20260622.Models
{
    public class GetTranslatedFileUrlResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetTranslatedFileUrlResponseBodyData Data { get; set; }
        public class GetTranslatedFileUrlResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The file download URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://gtm-translate-service-prod.oss-cn-zhangjiakou.aliyuncs.com/translations/replaced/a_file_992736840.pptx?Expires=1782738716&OSSAccessKeyId=STS.NZm6TgFWU2sgpBxs2UD154B9w&Signature=uPORIIsYjiwRFzoyNUN8Htnwdfc%3D&security-token=CAIS3gJ1q6Ft5B2yfSjIr5nYfe7Tq4h0hbGMcmTJlzIASL4Z24eSlTz2IHhMf3FtAuwft%2FU0mWFW7foSlrp6SJtIXleCZtF94oxN9h2gb4fb4woBanWd08%2FLI3OaLjKm9u2wCryLYbGwU%2FOpbE%2B%2B5U0X6LDmdDKkckW4OJmS8%2FBOZcgWWQ%2FKBlgvRq0hRG1YpdQdKGHaONu0LxfumRCwNkdzvRdmgm4NgsbWgO%2Fks0OC1ACnmrdM%2FdupesL0MPMBZskvD42Hu8VtbbfE3SJq7BxHybx7lqQs%2B02c5onGWwQKv0zfYrGJo4M0cF9jLqcmHutYtvH6jvlxpuGWjInt1RdGMKRHXj7YAZy63dDYCHRtm2ect12R0R3spTPvXvGd22tMCfkrqw7Ahz2PACvRGM5dh0AbW042tZHwaHNHYcJrPu9YH1QLobvGc7TkCSYBIdG7lRJ8EPtayyu0U3F2gASJGhqAATkIHCzHZWyr%2F8WJFcinsIxuI8iYoH3pOTZ2HJgDW38Zbu0NqMZmH%2BbRahVPiN7s4ckYmF50hCbgXt%2BdD9R6jB%2BkNufrVtN%2FAVgRMLOeEn2FZF0CCLlyjaIqq8QIxaPpDSLxpV6wZSh5enenoKm%2B1wunWRdd0gwG03k%2F4RCcDbb%2FIAA%3D">https://gtm-translate-service-prod.oss-cn-zhangjiakou.aliyuncs.com/translations/replaced/a_file_992736840.pptx?Expires=1782738716&amp;OSSAccessKeyId=STS.NZm6TgFWU2sgpBxs2UD154B9w&amp;Signature=uPORIIsYjiwRFzoyNUN8Htnwdfc%3D&amp;security-token=CAIS3gJ1q6Ft5B2yfSjIr5nYfe7Tq4h0hbGMcmTJlzIASL4Z24eSlTz2IHhMf3FtAuwft%2FU0mWFW7foSlrp6SJtIXleCZtF94oxN9h2gb4fb4woBanWd08%2FLI3OaLjKm9u2wCryLYbGwU%2FOpbE%2B%2B5U0X6LDmdDKkckW4OJmS8%2FBOZcgWWQ%2FKBlgvRq0hRG1YpdQdKGHaONu0LxfumRCwNkdzvRdmgm4NgsbWgO%2Fks0OC1ACnmrdM%2FdupesL0MPMBZskvD42Hu8VtbbfE3SJq7BxHybx7lqQs%2B02c5onGWwQKv0zfYrGJo4M0cF9jLqcmHutYtvH6jvlxpuGWjInt1RdGMKRHXj7YAZy63dDYCHRtm2ect12R0R3spTPvXvGd22tMCfkrqw7Ahz2PACvRGM5dh0AbW042tZHwaHNHYcJrPu9YH1QLobvGc7TkCSYBIdG7lRJ8EPtayyu0U3F2gASJGhqAATkIHCzHZWyr%2F8WJFcinsIxuI8iYoH3pOTZ2HJgDW38Zbu0NqMZmH%2BbRahVPiN7s4ckYmF50hCbgXt%2BdD9R6jB%2BkNufrVtN%2FAVgRMLOeEn2FZF0CCLlyjaIqq8QIxaPpDSLxpV6wZSh5enenoKm%2B1wunWRdd0gwG03k%2F4RCcDbb%2FIAA%3D</a></para>
            /// </summary>
            [NameInMap("DownloadUrl")]
            [Validation(Required=false)]
            public string DownloadUrl { get; set; }

            /// <summary>
            /// <para>The expiration time. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1774147442</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public long? ExpireTime { get; set; }

            /// <summary>
            /// <para>The name of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>translated_a_file.pptx</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The ASS file name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>source (16).ass</para>
            /// </summary>
            [NameInMap("SubtitleAssFileName")]
            [Validation(Required=false)]
            public string SubtitleAssFileName { get; set; }

            /// <summary>
            /// <para>The ASS download URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://gtm-translate-service-pre.oss-cn-zhangjiakou.aliyuncs.com/video-translate/subtitle/vt-51870/final.ass?Expires=1798536698&OSSAccessKeyId=STS.jq4DD8Z67V6VgPgHXU3duaCZP&Signature=9IBfMv5Qa09uwTtGGMJWixsUBD0%3D&response-content-disposition=attachment%3B%20filename%3D%22%3D%3FUTF-8%3FQ%3Fsource_%2816%29.ass%3F%3D%22%3B%20filename%2A%3DUTF-8%27%27source%2520%252816%2529.ass&security-token=CAIS4AJ1q6Ft5B2yfSjIi7KBD%2F6Mt%2BkW4fS9ZXbWrFgAP%2BtZjobxsjz2IHhMf3FtAuwft%2FU0mWFW7foSlrp6SJtIXleCZtF94oxN9h2gb4fb43IaZUDA1M%2FLI3OaLjKm9u2wCryLYbGwU%2FOpbE%2B%2B5U0X6LDmdDKkckW4OJmS8%2FBOZcgWWQ%2FKBlgvRq0hRG1YpdQdKGHaONu0LxfumRCwNkdzvRdmgm4NgsbWgO%2Fks0OC1ACnmrdM%2FdupesL0MPMBZskvD42Hu8VtbbfE3SJq7BxHybx7lqQs%2B02c5onGWwQKv0zfYrGJo4M0cF9jLqcmHutYtvH6jvlxpuGWjInt1RdGMKRHXj7YAZy63dDYCHRtm2ect12R0R3upTPvXvGd22tMCfnLKtSLbj%2FAUkhq%2FxoRZDvsOJGp8k7co%2FvTJGN9OGj%2FMHO0DrgBNCNbzrF2rmTzOlx7RXREhChzX0JSE8q%2BGsduGoABDVEFSVpy9q1767pcyiwTgM%2FAnr34kF%2FJgKs0YHBXX%2BK%2F4Pmp7ETg1kx0ctlN%2FTfkDON9qJpslG88aDodJ8UG0vAavX0jMac15lyc9PRXX3ejYTPl%2Fn2Q3C6wDkf6f68Sbui3ruCPLy%2FbK3ZZmWHi1hbXCWGNWg%2FHq1ZOa%2BzUclUgAA%3D%3D">https://gtm-translate-service-pre.oss-cn-zhangjiakou.aliyuncs.com/video-translate/subtitle/vt-51870/final.ass?Expires=1798536698&amp;OSSAccessKeyId=STS.jq4DD8Z67V6VgPgHXU3duaCZP&amp;Signature=9IBfMv5Qa09uwTtGGMJWixsUBD0%3D&amp;response-content-disposition=attachment%3B%20filename%3D%22%3D%3FUTF-8%3FQ%3Fsource_%2816%29.ass%3F%3D%22%3B%20filename%2A%3DUTF-8%27%27source%2520%252816%2529.ass&amp;security-token=CAIS4AJ1q6Ft5B2yfSjIi7KBD%2F6Mt%2BkW4fS9ZXbWrFgAP%2BtZjobxsjz2IHhMf3FtAuwft%2FU0mWFW7foSlrp6SJtIXleCZtF94oxN9h2gb4fb43IaZUDA1M%2FLI3OaLjKm9u2wCryLYbGwU%2FOpbE%2B%2B5U0X6LDmdDKkckW4OJmS8%2FBOZcgWWQ%2FKBlgvRq0hRG1YpdQdKGHaONu0LxfumRCwNkdzvRdmgm4NgsbWgO%2Fks0OC1ACnmrdM%2FdupesL0MPMBZskvD42Hu8VtbbfE3SJq7BxHybx7lqQs%2B02c5onGWwQKv0zfYrGJo4M0cF9jLqcmHutYtvH6jvlxpuGWjInt1RdGMKRHXj7YAZy63dDYCHRtm2ect12R0R3upTPvXvGd22tMCfnLKtSLbj%2FAUkhq%2FxoRZDvsOJGp8k7co%2FvTJGN9OGj%2FMHO0DrgBNCNbzrF2rmTzOlx7RXREhChzX0JSE8q%2BGsduGoABDVEFSVpy9q1767pcyiwTgM%2FAnr34kF%2FJgKs0YHBXX%2BK%2F4Pmp7ETg1kx0ctlN%2FTfkDON9qJpslG88aDodJ8UG0vAavX0jMac15lyc9PRXX3ejYTPl%2Fn2Q3C6wDkf6f68Sbui3ruCPLy%2FbK3ZZmWHi1hbXCWGNWg%2FHq1ZOa%2BzUclUgAA%3D%3D</a></para>
            /// </summary>
            [NameInMap("SubtitleAssUrl")]
            [Validation(Required=false)]
            public string SubtitleAssUrl { get; set; }

            /// <summary>
            /// <para>The SRT file name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>source (16).srt</para>
            /// </summary>
            [NameInMap("SubtitleSrtFileName")]
            [Validation(Required=false)]
            public string SubtitleSrtFileName { get; set; }

            /// <summary>
            /// <para>The SRT download URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://gtm-translate-service-pre.oss-cn-zhangjiakou.aliyuncs.com/video-translate/subtitle/vt-51870/final.srt?Expires=1798536698&OSSAccessKeyId=STS.jq4DD8Z67V6VgPgHXU3duaCZP&Signature=ZFT%2BfM4%2Be0RVAgdHMqD4LStbFG0%3D&response-content-disposition=attachment%3B%20filename%3D%22%3D%3FUTF-8%3FQ%3Fsource_%2816%29.srt%3F%3D%22%3B%20filename%2A%3DUTF-8%27%27source%2520%252816%2529.srt&security-token=CAIS4AJ1q6Ft5B2yfSjIi7KBD%2F6Mt%2BkW4fS9ZXbWrFgAP%2BtZjobxsjz2IHhMf3FtAuwft%2FU0mWFW7foSlrp6SJtIXleCZtF94oxN9h2gb4fb43IaZUDA1M%2FLI3OaLjKm9u2wCryLYbGwU%2FOpbE%2B%2B5U0X6LDmdDKkckW4OJmS8%2FBOZcgWWQ%2FKBlgvRq0hRG1YpdQdKGHaONu0LxfumRCwNkdzvRdmgm4NgsbWgO%2Fks0OC1ACnmrdM%2FdupesL0MPMBZskvD42Hu8VtbbfE3SJq7BxHybx7lqQs%2B02c5onGWwQKv0zfYrGJo4M0cF9jLqcmHutYtvH6jvlxpuGWjInt1RdGMKRHXj7YAZy63dDYCHRtm2ect12R0R3upTPvXvGd22tMCfnLKtSLbj%2FAUkhq%2FxoRZDvsOJGp8k7co%2FvTJGN9OGj%2FMHO0DrgBNCNbzrF2rmTzOlx7RXREhChzX0JSE8q%2BGsduGoABDVEFSVpy9q1767pcyiwTgM%2FAnr34kF%2FJgKs0YHBXX%2BK%2F4Pmp7ETg1kx0ctlN%2FTfkDON9qJpslG88aDodJ8UG0vAavX0jMac15lyc9PRXX3ejYTPl%2Fn2Q3C6wDkf6f68Sbui3ruCPLy%2FbK3ZZmWHi1hbXCWGNWg%2FHq1ZOa%2BzUclUgAA%3D%3D">https://gtm-translate-service-pre.oss-cn-zhangjiakou.aliyuncs.com/video-translate/subtitle/vt-51870/final.srt?Expires=1798536698&amp;OSSAccessKeyId=STS.jq4DD8Z67V6VgPgHXU3duaCZP&amp;Signature=ZFT%2BfM4%2Be0RVAgdHMqD4LStbFG0%3D&amp;response-content-disposition=attachment%3B%20filename%3D%22%3D%3FUTF-8%3FQ%3Fsource_%2816%29.srt%3F%3D%22%3B%20filename%2A%3DUTF-8%27%27source%2520%252816%2529.srt&amp;security-token=CAIS4AJ1q6Ft5B2yfSjIi7KBD%2F6Mt%2BkW4fS9ZXbWrFgAP%2BtZjobxsjz2IHhMf3FtAuwft%2FU0mWFW7foSlrp6SJtIXleCZtF94oxN9h2gb4fb43IaZUDA1M%2FLI3OaLjKm9u2wCryLYbGwU%2FOpbE%2B%2B5U0X6LDmdDKkckW4OJmS8%2FBOZcgWWQ%2FKBlgvRq0hRG1YpdQdKGHaONu0LxfumRCwNkdzvRdmgm4NgsbWgO%2Fks0OC1ACnmrdM%2FdupesL0MPMBZskvD42Hu8VtbbfE3SJq7BxHybx7lqQs%2B02c5onGWwQKv0zfYrGJo4M0cF9jLqcmHutYtvH6jvlxpuGWjInt1RdGMKRHXj7YAZy63dDYCHRtm2ect12R0R3upTPvXvGd22tMCfnLKtSLbj%2FAUkhq%2FxoRZDvsOJGp8k7co%2FvTJGN9OGj%2FMHO0DrgBNCNbzrF2rmTzOlx7RXREhChzX0JSE8q%2BGsduGoABDVEFSVpy9q1767pcyiwTgM%2FAnr34kF%2FJgKs0YHBXX%2BK%2F4Pmp7ETg1kx0ctlN%2FTfkDON9qJpslG88aDodJ8UG0vAavX0jMac15lyc9PRXX3ejYTPl%2Fn2Q3C6wDkf6f68Sbui3ruCPLy%2FbK3ZZmWHi1hbXCWGNWg%2FHq1ZOa%2BzUclUgAA%3D%3D</a></para>
            /// </summary>
            [NameInMap("SubtitleSrtUrl")]
            [Validation(Required=false)]
            public string SubtitleSrtUrl { get; set; }

            /// <summary>
            /// <para>Indicates whether credits need to be topped up. A value of true indicates that the balance is insufficient during freezing. A value of false indicates that the download URL of the translated file is successfully obtained.</para>
            /// </summary>
            [NameInMap("TopUpRequired")]
            [Validation(Required=false)]
            public bool? TopUpRequired { get; set; }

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
        /// <para>18D108E8-9625-5A26-BF0C-23EA0A2646B3</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
