// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class DownloadBindDevicesTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code that indicates the business processing result. If the call fails, you can use this code along with the error message for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARAM_ERROR</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The template download result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DownloadBindDevicesTemplateResponseBodyData Data { get; set; }
        public class DownloadBindDevicesTemplateResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The download URL of the template for batch importing restricted logon devices.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://download.example.com/device-import-template.xlsx">https://download.example.com/device-import-template.xlsx</a></para>
            /// </summary>
            [NameInMap("DownloadUrl")]
            [Validation(Required=false)]
            public string DownloadUrl { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>parameter error</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which is used to trace the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful. true indicates success, and false indicates failure.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
