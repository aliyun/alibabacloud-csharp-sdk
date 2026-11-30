// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitTraceM3u8JobRequest : TeaModel {
        /// <summary>
        /// <para>The URI of the key server.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://cipher.abc.com">https://cipher.abc.com</a></para>
        /// </summary>
        [NameInMap("KeyUri")]
        [Validation(Required=false)]
        public string KeyUri { get; set; }

        /// <summary>
        /// <para>The OSS output address of the m3u8 file.</para>
        /// <remarks>
        /// <para>The region of the OSS bucket must be the same as the region of the current MPS.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public SubmitTraceM3u8JobRequestOutput Output { get; set; }
        public class SubmitTraceM3u8JobRequestOutput : TeaModel {
            /// <summary>
            /// <para>The output file information. OSS addresses are supported. The OSS address rules are as follows:</para>
            /// <ol>
            /// <item><description><para>oss://bucket/object</para>
            /// </description></item>
            /// <item><description><para>http(s)://bucket.oss-[regionId].aliyuncs.com/object
            /// where bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</para>
            /// </description></item>
            /// </ol>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://bucket/object</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The output file type. Valid values:</para>
            /// <ol>
            /// <item><description>OSS: OSS file address.</description></item>
            /// </ol>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The watermark job parameters. The value is a JSON string. The following parameters are supported:</para>
        /// <list type="bullet">
        /// <item><description><para>m3u8Type: the algorithm type. Default value: v1.</para>
        /// <list type="bullet">
        /// <item><description><para>v1: generates an m3u8 file with an absolute path, which can be played directly. The signature authentication is valid for 24 hours. After the authentication expires, you must resubmit the job to obtain the m3u8 file.</para>
        /// </description></item>
        /// <item><description><para>v2: generates an m3u8 file with a relative path, which must be placed in the same directory as the TS files.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;m3u8Type&quot;:&quot;v1&quot;}</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

        /// <summary>
        /// <para>The tracing watermark information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Traceability Watermark Test</para>
        /// </summary>
        [NameInMap("Trace")]
        [Validation(Required=false)]
        public string Trace { get; set; }

        /// <summary>
        /// <para>The media ID of the processed tracing watermark AB stream. You can obtain this ID from the response parameters of the operation that submits a video tracing watermark AB stream job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>437bd2b516ffda105d07b12a9a82****</para>
        /// </summary>
        [NameInMap("TraceMediaId")]
        [Validation(Required=false)]
        public string TraceMediaId { get; set; }

    }

}
