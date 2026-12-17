// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitCopyrightJobRequest : TeaModel {
        /// <summary>
        /// <para>The callback URL for the node result. Currently, only HTTP URLs are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example.com/callback">http://example.com/callback</a></para>
        /// </summary>
        [NameInMap("CallBack")]
        [Validation(Required=false)]
        public string CallBack { get; set; }

        /// <summary>
        /// <para>The description of the watermark information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Address: Chuanhe Road, Shangke Road, Pudong New Area, Shanghai</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The OSS URL of the media file to which you want to add a watermark. Currently, only video files are supported. The value is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Input details</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The region of the OSS bucket must be the same as the region where MPS is deployed.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Bucket: the name of the OSS bucket for the input file.</description></item>
        /// <item><description>Location: the region where OSS is deployed. The region must be the same as the region where MPS is deployed.</description></item>
        /// <item><description>Object: the OSS object to be processed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;example-bucket&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;example.mp4&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The watermark level, which indicates the embedding channel. Valid values: 0 (u channel), 1 (uv channel), and 2 (yuv channel).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public long? Level { get; set; }

        /// <summary>
        /// <para>The watermark information to be added.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>T-Head Semiconductor</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The OSS URL for the output file. The value is a JSON object.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The region of the OSS bucket must be the same as the region where MPS is deployed.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;example-bucket&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;example_result.mp4&quot;}</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public string Output { get; set; }

        /// <summary>
        /// <para>The parameters for the watermark job. The value is a JSON string. The following parameters are supported:</para>
        /// <list type="bullet">
        /// <item><description>algoType: the algorithm type. Default value: v1.<list type="bullet">
        /// <item><description>v1: long video copyright watermark. Only videos longer than 3 minutes are supported.</description></item>
        /// <item><description>v2: short video copyright watermark.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;algoType&quot;:&quot;v2&quot;}</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

        /// <summary>
        /// <para>The start time of watermark embedding, in seconds. If you do not specify this parameter, the default value is 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The total duration of watermark embedding, in seconds. If you do not specify this parameter, the default value is the duration of the video.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TotalTime")]
        [Validation(Required=false)]
        public long? TotalTime { get; set; }

        /// <summary>
        /// <para>The video URL that supports public network access. If you specify this parameter, it is preferentially used as the node input. Otherwise, the Input parameter is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com/video/test.mp4">http://www.example.com/video/test.mp4</a></para>
        /// </summary>
        [NameInMap("Url")]
        [Validation(Required=false)]
        public string Url { get; set; }

        /// <summary>
        /// <para>The custom user data. The maximum length is 1,024 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
