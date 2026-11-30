// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListSearchLibResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>3B-0E1A-586A-AC29-742247</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of search library information.</para>
        /// </summary>
        [NameInMap("SearchLibInfoList")]
        [Validation(Required=false)]
        public List<ListSearchLibResponseBodySearchLibInfoList> SearchLibInfoList { get; set; }
        public class ListSearchLibResponseBodySearchLibInfoList : TeaModel {
            /// <summary>
            /// <para>The index information.</para>
            /// </summary>
            [NameInMap("IndexInfo")]
            [Validation(Required=false)]
            public List<ListSearchLibResponseBodySearchLibInfoListIndexInfo> IndexInfo { get; set; }
            public class ListSearchLibResponseBodySearchLibInfoListIndexInfo : TeaModel {
                /// <summary>
                /// <para>The index readiness status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Initializing: Active.</description></item>
                /// <item><description>Normal: Inactive.</description></item>
                /// <item><description>Fail: Failed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Normal</para>
                /// </summary>
                [NameInMap("IndexReadiness")]
                [Validation(Required=false)]
                public string IndexReadiness { get; set; }

                /// <summary>
                /// <para>The index status. Default value: Active. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Active: Active.</description></item>
                /// <item><description>Deactive: Inactive.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Active</para>
                /// </summary>
                [NameInMap("IndexStatus")]
                [Validation(Required=false)]
                public string IndexStatus { get; set; }

                /// <summary>
                /// <para>The index type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>mm: Large model.</description></item>
                /// <item><description>face: Face.</description></item>
                /// <item><description>aiLabel: Intelligent tag.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>face</para>
                /// </summary>
                [NameInMap("IndexType")]
                [Validation(Required=false)]
                public string IndexType { get; set; }

            }

            /// <summary>
            /// <para>The search library configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;faceGroupIds&quot;:&quot;xxx1,xxx2,xx3&quot;}</para>
            /// </summary>
            [NameInMap("SearchLibConfig")]
            [Validation(Required=false)]
            public string SearchLibConfig { get; set; }

            /// <summary>
            /// <para>The search library name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>faceSearchLib</para>
            /// </summary>
            [NameInMap("SearchLibName")]
            [Validation(Required=false)]
            public string SearchLibName { get; set; }

            /// <summary>
            /// <para>The status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>normal: Normal.</description></item>
            /// <item><description>deleting: Deleting.</description></item>
            /// <item><description>deleteFail: Deletion failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>normal</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

        /// <summary>
        /// <para>The total count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
