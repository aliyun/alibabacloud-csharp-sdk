// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20171214.Models
{
    public class ModifyAccountRelationRequest : TeaModel {
        /// <summary>
        /// <para>The display name, which is displayed on the page to clarify the account usage scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>User nickname</para>
        /// </summary>
        [NameInMap("ChildNick")]
        [Validation(Required=false)]
        public string ChildNick { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account UID of the linked account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1512996702208737</para>
        /// </summary>
        [NameInMap("ChildUserId")]
        [Validation(Required=false)]
        public long? ChildUserId { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud UID of the main account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1738376485192612</para>
        /// </summary>
        [NameInMap("ParentUserId")]
        [Validation(Required=false)]
        public long? ParentUserId { get; set; }

        /// <summary>
        /// <para>The permissions that can be updated. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SYNCHRONIZE_FINANCE_IDENTITY: Allows synchronizing the credit-based payment identity to the linked account.</description></item>
        /// <item><description>SYNCHRONIZE_FINANCE_DISCOUNT_POLICY_TO_TARGET: Allows synchronizing discounts to the linked account.</description></item>
        /// <item><description>FORBID_WITHDRAW_CASH: Prohibits the linked account from withdrawing the balance.</description></item>
        /// <item><description>FORBID_MANAGE_INVOICE: Prohibits the linked account from managing invoices.</description></item>
        /// <item><description>CHECK_FINANCE_INFO: Allows viewing the account linking information.</description></item>
        /// <item><description>MANAGE_TARGET_INVOICE: Allows managing invoices of the target account.</description></item>
        /// <item><description>CHECK_TARGET_CONSUMPTION: Allows viewing the consumption information of the linked account.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;SYNCHRONIZE_FINANCE_IDENTITY&quot;]</para>
        /// </summary>
        [NameInMap("PermissionCodes")]
        [Validation(Required=false)]
        public List<string> PermissionCodes { get; set; }

        /// <summary>
        /// <para>The relationship ID. Obtain the value from the relationId field returned by the QueryRelationList operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>51463</para>
        /// </summary>
        [NameInMap("RelationId")]
        [Validation(Required=false)]
        public long? RelationId { get; set; }

        /// <summary>
        /// <para>The update action. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ADD: add</description></item>
        /// <item><description>DELETE: delete</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ADD</para>
        /// </summary>
        [NameInMap("RelationOperation")]
        [Validation(Required=false)]
        public string RelationOperation { get; set; }

        /// <summary>
        /// <para>The relationship type. Currently, only enterprise_group is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise_group</para>
        /// </summary>
        [NameInMap("RelationType")]
        [Validation(Required=false)]
        public string RelationType { get; set; }

        /// <summary>
        /// <para>The unique request ID, which is used to identify the request and facilitate troubleshooting.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>request_id</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Role update is not currently supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;trusteeship&quot;]</para>
        /// </summary>
        [NameInMap("RoleCodes")]
        [Validation(Required=false)]
        public List<string> RoleCodes { get; set; }

    }

}
