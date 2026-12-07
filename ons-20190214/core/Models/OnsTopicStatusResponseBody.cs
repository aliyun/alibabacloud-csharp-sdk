// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsTopicStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The data structure that stores the queried topic information.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public OnsTopicStatusResponseBodyData Data { get; set; }
        public class OnsTopicStatusResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ready time of the latest message in the current topic. If no messages exist in the topic, the value of this parameter is 0.</para>
            /// <para>The value of this parameter is a UNIX timestamp in milliseconds.</para>
            /// <para>For more information about ready messages and ready time, see <a href="https://help.aliyun.com/document_detail/29533.html">Glossary</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1570864984364</para>
            /// </summary>
            [NameInMap("LastTimeStamp")]
            [Validation(Required=false)]
            public long? LastTimeStamp { get; set; }

            /// <summary>
            /// <para>The permission code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>2</b>: Publishing is allowed.</description></item>
            /// <item><description><b>4</b>: Subscribing is allowed.</description></item>
            /// <item><description><b>6</b>: Publishing and subscribing are allowed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("Perm")]
            [Validation(Required=false)]
            public int? Perm { get; set; }

            /// <summary>
            /// <para>The total number of messages in all partitions of the current topic.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2310</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID. This is a common parameter. Each request ID is unique and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>427EE49D-D762-41FB-8F3D-9BAC96C3****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
