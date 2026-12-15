// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ListContextModelsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of context model summaries on the current page, sorted in descending order of update time. If no matches are found or the page number is out of bounds, an empty array [] is returned. The summaries do not include <c>sources</c> and <c>updatedAt</c>. To obtain complete information, call GetContextModel.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListContextModelsResponseBodyItems> Items { get; set; }
        public class ListContextModelsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The time when the model was created. The time is in RFC 3339 UTC format, such as 2026-07-09T05:33:37Z.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-07-09T05:33:37Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The description of the model. The description can be up to 1,024 characters in length. If no description is specified, an empty string &quot;&quot; is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>End-to-end coverage from order creation to payment</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The display name. If no display name is set, an empty string <c>&quot;&quot;</c> is returned, and the value is not backfilled with <c>name</c>. When displaying the name, use <c>displayName || name</c> as a fallback.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Order analysis model</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The identifier of the context model. The identifier is unique within the same Alibaba Cloud account and cannot be modified after creation. It can be passed as a path parameter to operations such as GetContextModel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>orders</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The actual page number that takes effect. If the specified page number is less than 1, it is processed as 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("page")]
        [Validation(Required=false)]
        public long? Page { get; set; }

        /// <summary>
        /// <para>The actual page size that takes effect. If the specified value is less than 1, the default value 20 is used. If the specified value is greater than 1000, it is processed as 1000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("size")]
        [Validation(Required=false)]
        public long? Size { get; set; }

        /// <summary>
        /// <para>The total number of context models that meet the filter conditions. This value is not affected by pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
