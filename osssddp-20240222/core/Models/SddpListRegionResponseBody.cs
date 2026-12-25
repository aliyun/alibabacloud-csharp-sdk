// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpListRegionResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of regions that contain synchronized OSS buckets.</para>
        /// </summary>
        [NameInMap("RegionList")]
        [Validation(Required=false)]
        public List<SddpListRegionResponseBodyRegionList> RegionList { get; set; }
        public class SddpListRegionResponseBodyRegionList : TeaModel {
            /// <summary>
            /// <para>The number of synchronized buckets in the region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("BucketCount")]
            [Validation(Required=false)]
            public long? BucketCount { get; set; }

            /// <summary>
            /// <para>The OSS region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The OSS region name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China (Hangzhou)</para>
            /// </summary>
            [NameInMap("RegionName")]
            [Validation(Required=false)]
            public string RegionName { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
