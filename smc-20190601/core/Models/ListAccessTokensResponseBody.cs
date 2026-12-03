// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class ListAccessTokensResponseBody : TeaModel {
        [NameInMap("AccessTokens")]
        [Validation(Required=false)]
        public ListAccessTokensResponseBodyAccessTokens AccessTokens { get; set; }
        public class ListAccessTokensResponseBodyAccessTokens : TeaModel {
            [NameInMap("AccessToken")]
            [Validation(Required=false)]
            public List<ListAccessTokensResponseBodyAccessTokensAccessToken> AccessToken { get; set; }
            public class ListAccessTokensResponseBodyAccessTokensAccessToken : TeaModel {
                [NameInMap("AccessTokenId")]
                [Validation(Required=false)]
                public string AccessTokenId { get; set; }

                [NameInMap("Count")]
                [Validation(Required=false)]
                public string Count { get; set; }

                [NameInMap("CreationTime")]
                [Validation(Required=false)]
                public string CreationTime { get; set; }

                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                [NameInMap("RegisteredCount")]
                [Validation(Required=false)]
                public string RegisteredCount { get; set; }

                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                [NameInMap("TimeToLiveInDays")]
                [Validation(Required=false)]
                public string TimeToLiveInDays { get; set; }

            }

        }

        /// <summary>
        /// <para>The number of entries per page. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>10</description></item>
        /// <item><description>20</description></item>
        /// <item><description>50</description></item>
        /// </list>
        /// <para>Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E2DA3097-79B9-53AE-B0DF-281DC54F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of migration sources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
