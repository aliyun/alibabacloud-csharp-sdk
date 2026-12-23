// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class ListUserInvitationCodesRequest : TeaModel {
        /// <summary>
        /// <para>Filters by enterprise AD domain name (applicable only to AD accounts). If this parameter is not specified, no filtering is performed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>corp.example.com</para>
        /// </summary>
        [NameInMap("AdDomain")]
        [Validation(Required=false)]
        public string AdDomain { get; set; }

        /// <summary>
        /// <para>The user logon name. Queries all matching records of the user by exact match of the logon name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-001</para>
        /// </summary>
        [NameInMap("EndUserId")]
        [Validation(Required=false)]
        public string EndUserId { get; set; }

        /// <summary>
        /// <para>The user-specific eight-digit management invitation code. Exact match is performed as a string, and leading zeros are retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01234567</para>
        /// </summary>
        [NameInMap("InvitationCode")]
        [Validation(Required=false)]
        public string InvitationCode { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Specifies the keyword for exact matching of the invitation code or the user logon name EndUserId. Leading and trailing whitespaces are removed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-001</para>
        /// </summary>
        [NameInMap("SearchKeyword")]
        [Validation(Required=false)]
        public string SearchKeyword { get; set; }

        /// <summary>
        /// <para>Filters by usage status. ACTIVE indicates that the binding is not completed, and USED indicates that the binding is completed. To determine whether the code has expired, read Expired.</para>
        /// 
        /// <b>Example:</b>
        /// <para>USED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Filters by the ID of the terminal group to which the invitation code belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tg-example</para>
        /// </summary>
        [NameInMap("TerminalGroupId")]
        [Validation(Required=false)]
        public string TerminalGroupId { get; set; }

        /// <summary>
        /// <para>The display name used to search for the user. If no matching user is found, an empty list is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Xiaoyun</para>
        /// </summary>
        [NameInMap("UserName")]
        [Validation(Required=false)]
        public string UserName { get; set; }

        /// <summary>
        /// <para>Filters by account type. Valid values: SIMPLE (convenience account) and AD (enterprise AD domain account). If this parameter is not specified, no filtering is performed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AD</para>
        /// </summary>
        [NameInMap("UserType")]
        [Validation(Required=false)]
        public string UserType { get; set; }

    }

}
