// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudfw20171207.Models
{
    public class DescribeAddressBookShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of member accounts in the asset address book.</para>
        /// </summary>
        [NameInMap("AssetMemberUids")]
        [Validation(Required=false)]
        public string AssetMemberUidsShrink { get; set; }

        /// <summary>
        /// <para>The port contained in the address books to query. This parameter takes effect only when the <b>GroupType</b> parameter is set to <b>port</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("ContainPort")]
        [Validation(Required=false)]
        public string ContainPort { get; set; }

        /// <summary>
        /// <para>The Settings for the page number of the current page during paging in a paged query.</para>
        /// <para>Default value: 1. This value indicates that data on the first page is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public string CurrentPage { get; set; }

        /// <summary>
        /// <para>The type of the address book.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, IP address books and ECS tag-based address books are queried.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ip</para>
        /// </summary>
        [NameInMap("GroupType")]
        [Validation(Required=false)]
        public string GroupType { get; set; }

        /// <summary>
        /// <para>The unique ID of the address book.</para>
        /// 
        /// <b>Example:</b>
        /// <para>f04ac7ce-628b-4cb7-be61-310222b7****</para>
        /// </summary>
        [NameInMap("GroupUuid")]
        [Validation(Required=false)]
        public string GroupUuid { get; set; }

        /// <summary>
        /// <para>The language of the address book description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The Settings for the number of address books contained on each page during paging in a paged query.</para>
        /// <para>Default value: 10. This value indicates that 10 results are returned on each page. Maximum value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public string PageSize { get; set; }

        /// <summary>
        /// <para>The search condition. Enter the information about the address book that you want to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.0.XX.XX</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

    }

}
