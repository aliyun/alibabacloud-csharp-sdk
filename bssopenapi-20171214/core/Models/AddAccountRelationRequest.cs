// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20171214.Models
{
    public class AddAccountRelationRequest : TeaModel {
        /// <summary>
        /// <para>The display name. It is displayed on the page to help identify the scenarios of the account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Project xxx</para>
        /// </summary>
        [NameInMap("ChildNick")]
        [Validation(Required=false)]
        public string ChildNick { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account UID of the linked account.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1512996702208737</para>
        /// </summary>
        [NameInMap("ChildUserId")]
        [Validation(Required=false)]
        public long? ChildUserId { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud UID of the main account.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1738376485192612</para>
        /// </summary>
        [NameInMap("ParentUserId")]
        [Validation(Required=false)]
        public long? ParentUserId { get; set; }

        /// <summary>
        /// <para>The permissions granted to the linked account. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SYNCHRONIZE_FINANCE_IDENTITY: Allows the synchronization of the credit-based payment identity to the associated account.</description></item>
        /// <item><description>SYNCHRONIZE_FINANCE_DISCOUNT_POLICY_TO_TARGET: Allows the synchronization of discounts to the associated account.</description></item>
        /// <item><description>FORBID_WITHDRAW_CASH: Prohibits the associated account from withdrawing cash from the account balance.</description></item>
        /// <item><description>FORBID_MANAGE_INVOICE: Prohibits the associated account from managing invoices.</description></item>
        /// <item><description>CHECK_FINANCE_INFO: Allows viewing the account linking information.</description></item>
        /// <item><description>MANAGE_TARGET_INVOICE: Allows managing invoices of the associated account.</description></item>
        /// <item><description>CHECK_TARGET_CONSUMPTION: Allows viewing the consumption information of the associated account.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;SYNCHRONIZE_FINANCE_IDENTITY&quot;]</para>
        /// </summary>
        [NameInMap("PermissionCodes")]
        [Validation(Required=false)]
        public List<string> PermissionCodes { get; set; }

        /// <summary>
        /// <para>The relationship type. Valid values: enterprise_group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise_group</para>
        /// </summary>
        [NameInMap("RelationType")]
        [Validation(Required=false)]
        public string RelationType { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. It is used to mark a request and facilitate troubleshooting.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>32324242444</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The role granted to the linked account. Currently, only the finance trusteeship role (trusteeship) is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;trusteeship&quot;]</para>
        /// </summary>
        [NameInMap("RoleCodes")]
        [Validation(Required=false)]
        public List<string> RoleCodes { get; set; }

    }

}
