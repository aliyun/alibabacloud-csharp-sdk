// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListAttackPathWhitelistResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of attack path whitelists.</para>
        /// </summary>
        [NameInMap("AttackPathWhitelistList")]
        [Validation(Required=false)]
        public List<ListAttackPathWhitelistResponseBodyAttackPathWhitelistList> AttackPathWhitelistList { get; set; }
        public class ListAttackPathWhitelistResponseBodyAttackPathWhitelistList : TeaModel {
            /// <summary>
            /// <para>The ID of the attack path whitelist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>apwl-b33dec0acf9b42aabde032d656c0****</para>
            /// </summary>
            [NameInMap("AttackPathWhitelistId")]
            [Validation(Required=false)]
            public string AttackPathWhitelistId { get; set; }

            /// <summary>
            /// <para>The timestamp of the last modification. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1731897750000</para>
            /// </summary>
            [NameInMap("LastModifiedTimestamp")]
            [Validation(Required=false)]
            public long? LastModifiedTimestamp { get; set; }

            /// <summary>
            /// <para>The name of the path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs_get_credential_by_create_login_profile</para>
            /// </summary>
            [NameInMap("PathName")]
            [Validation(Required=false)]
            public string PathName { get; set; }

            /// <summary>
            /// <para>The type of the path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>role_escalation</para>
            /// </summary>
            [NameInMap("PathType")]
            [Validation(Required=false)]
            public string PathType { get; set; }

            /// <summary>
            /// <para>The remark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The name of the whitelist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("WhitelistName")]
            [Validation(Required=false)]
            public string WhitelistName { get; set; }

            /// <summary>
            /// <para>The type of the whitelist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PART_ASSET</para>
            /// </summary>
            [NameInMap("WhitelistType")]
            [Validation(Required=false)]
            public string WhitelistType { get; set; }

        }

        /// <summary>
        /// <para>The page information during paging in a paged query.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListAttackPathWhitelistResponseBodyPageInfo PageInfo { get; set; }
        public class ListAttackPathWhitelistResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries displayed on the current page during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The current page number during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>49</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>89AD16CC-97EE-50F3-9B12-9E28E5C8****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
