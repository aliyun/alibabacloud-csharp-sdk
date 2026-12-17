// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitTraceExtractJobRequest : TeaModel {
        /// <summary>
        /// <para>The callback URL for job results. Only HTTP URLs are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example.com/callback">http://example.com/callback</a></para>
        /// </summary>
        [NameInMap("CallBack")]
        [Validation(Required=false)]
        public string CallBack { get; set; }

        /// <summary>
        /// <para>The OSS address of the input file for trace watermark extraction.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;example&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;example.mp4&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>Parameters for the extraction job, specified as a JSON string. The following parameter is supported:</para>
        /// <list type="bullet">
        /// <item><description><para>m3u8Type: The algorithm type. Default: v1.</para>
        /// <list type="bullet">
        /// <item><description><para>v1: Extracts an M3U8 file with an absolute path.</para>
        /// </description></item>
        /// <item><description><para>v2: Extracts an M3U8 file with a relative path.</para>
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
        /// <para>A publicly accessible URL of the video file. If specified, this URL is used as the job input and takes precedence over the Input parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com/video/test.mp4">http://www.example.com/video/test.mp4</a></para>
        /// </summary>
        [NameInMap("Url")]
        [Validation(Required=false)]
        public string Url { get; set; }

        /// <summary>
        /// <para>User-defined data. Maximum length: 1,024 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
