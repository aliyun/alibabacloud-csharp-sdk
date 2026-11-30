// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitSyncMediaInfoJobRequest : TeaModel {
        /// <summary>
        /// <para>The input of the job.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public SubmitSyncMediaInfoJobRequestInput Input { get; set; }
        public class SubmitSyncMediaInfoJobRequestInput : TeaModel {
            /// <summary>
            /// <para>The media value.</para>
            /// <list type="bullet">
            /// <item><description><para>If Type is set to OSS, the value is a URL. Both OSS and HTTP protocols are supported.</para>
            /// <remarks>
            /// <para>The OSS bucket in the URL must be added to <a href="https://help.aliyun.com/document_detail/609918.html">Storage Management</a> in IMS before use.</para>
            /// </remarks>
            /// </description></item>
            /// <item><description><para>If Type is set to Media, the value is a media asset ID.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://bucket/path/to/video.mp4</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The media object type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>OSS: OSS file.</description></item>
            /// <item><description>Media: media asset ID.</description></item>
            /// </list>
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
        /// <para>The name of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>job-name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The scheduling parameters. This parameter is optional.</para>
        /// </summary>
        [NameInMap("ScheduleConfig")]
        [Validation(Required=false)]
        public SubmitSyncMediaInfoJobRequestScheduleConfig ScheduleConfig { get; set; }
        public class SubmitSyncMediaInfoJobRequestScheduleConfig : TeaModel {
            /// <summary>
            /// <para>The ID of the pipeline.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e37ebee5d98b4781897f6086e89f9c56</para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public string PipelineId { get; set; }

            /// <summary>
            /// <para>The priority of the job. A larger value indicates a higher priority. Valid values: 1 to 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

        }

        /// <summary>
        /// <para>The user data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-data</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
