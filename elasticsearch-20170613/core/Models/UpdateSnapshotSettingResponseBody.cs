// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class UpdateSnapshotSettingResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5FFD9ED4-C2EC-4E89-B22B-1ACB6FE1D****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The returned result.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public UpdateSnapshotSettingResponseBodyResult Result { get; set; }
        public class UpdateSnapshotSettingResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>Indicates whether automatic backup is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>The list of indexes to back up.</para>
            /// </summary>
            [NameInMap("indices")]
            [Validation(Required=false)]
            public List<string> Indices { get; set; }

            /// <summary>
            /// <para>The start time for automatic backups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0 0 01 ? * * *</para>
            /// </summary>
            [NameInMap("quartzRegex")]
            [Validation(Required=false)]
            public string QuartzRegex { get; set; }

        }

    }

}
