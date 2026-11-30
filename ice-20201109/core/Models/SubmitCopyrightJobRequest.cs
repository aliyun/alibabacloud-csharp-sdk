// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitCopyrightJobRequest : TeaModel {
        /// <summary>
        /// <para>The description of the watermark information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Task description</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The video file to which the watermark is to be added.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The region of the OSS file or media asset must be the same as the region of the current IMS.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public SubmitCopyrightJobRequestInput Input { get; set; }
        public class SubmitCopyrightJobRequestInput : TeaModel {
            /// <summary>
            /// <para>The information about the input file. Both OSS URLs and media asset IDs are supported.
            /// The OSS URL rules are as follows:</para>
            /// <ol>
            /// <item><description><para>oss://bucket/object</para>
            /// </description></item>
            /// <item><description><para>http(s)://bucket.oss-[regionId].aliyuncs.com/object</para>
            /// </description></item>
            /// </ol>
            /// <para>In the URLs, bucket is the name of the OSS bucket that is in the same region as the current project, and object is the file path.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://bucket/object</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The type of the input file. Valid values:</para>
            /// <ol>
            /// <item><description>OSS: the URL of the OSS file.</description></item>
            /// <item><description>Media: the ID of the media asset.</description></item>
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
        /// <para>The watermark level, which indicates the embedding channel. Valid values: 0 (0u), 1 (1uv), and 2 (2yuv).</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public long? Level { get; set; }

        /// <summary>
        /// <para>The watermark information to be added.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Copyright watermark test</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The URL of the output file.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The region of OSS must be the same as the region of the current IMS.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public SubmitCopyrightJobRequestOutput Output { get; set; }
        public class SubmitCopyrightJobRequestOutput : TeaModel {
            /// <summary>
            /// <para>The information about the output file. Only OSS URLs are supported. The OSS URL rules are as follows:</para>
            /// <ol>
            /// <item><description><para>oss://bucket/object</para>
            /// </description></item>
            /// <item><description><para>http(s)://bucket.oss-[regionId].aliyuncs.com/object
            /// In the URLs, bucket is the name of the OSS bucket that is in the same region as the current project, and object is the file path.</para>
            /// </description></item>
            /// </ol>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/output.mp4</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The type of the output file. Valid values:</para>
            /// <ol>
            /// <item><description>OSS: the URL of the OSS file.</description></item>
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
        /// <para>The parameters of the watermark job, in the JSON string format. The following parameters are supported:</para>
        /// <list type="bullet">
        /// <item><description>algoType: the algorithm type. Default value: v1.<list type="bullet">
        /// <item><description>v1: long video copyright watermark, which supports only videos longer than 3 minutes.</description></item>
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
        /// <para>The start time of the watermark, in seconds. If you do not specify this parameter, the default value is 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The end time of the watermark, in seconds. If you do not specify this parameter, the default value is the duration of the video.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TotalTime")]
        [Validation(Required=false)]
        public long? TotalTime { get; set; }

        /// <summary>
        /// <para>The user-defined data, with a maximum length of 1,024 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
