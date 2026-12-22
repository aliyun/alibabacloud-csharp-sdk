// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateCompositeBizConditionRequest : TeaModel {
        /// <summary>
        /// <para>Required. The ID of the composite business condition. You can obtain this ID from CreateCompositeBizCondition.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223544</para>
        /// </summary>
        [NameInMap("BizConditionId")]
        [Validation(Required=false)]
        public long? BizConditionId { get; set; }

        /// <summary>
        /// <para>Required. Pass this parameter as a JSON object. You must provide at least one change in addition to BizEntityId. Example: {&quot;BizEntityId&quot;:202,&quot;Expression&quot;:&quot;is_paid AND is_online&quot;}. Replace the ID, name, and expression in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public UpdateCompositeBizConditionRequestCommand Command { get; set; }
        public class UpdateCompositeBizConditionRequestCommand : TeaModel {
            /// <summary>
            /// <para>Required. The ID of the online business object or business activity in the current business unit. You must pass the original ID even if you only modify the description. You can switch entities only when the status is DRAFT. When switching, you must also pass a new Expression.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223386</para>
            /// </summary>
            [NameInMap("BizEntityId")]
            [Validation(Required=false)]
            public long? BizEntityId { get; set; }

            /// <summary>
            /// <para>Optional. The business meaning. If omitted, the current description is retained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0az</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Optional. The new Chinese name. If you only modify the Chinese name, you must still retain other required parameters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Edit c21c3ac0az</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Optional when modifying only basic information. Required when switching business entities. Specify at least two submitted, unique English names of conditions that belong to the same entity, separated by spaces. Use only AND or only OR, such as is_paid AND is_online. Each name must be 1 to 64 characters in length and can contain only letters, digits, and underscores. It is case-insensitive. Do not mix operators, use parentheses, use NOT, or reference the condition itself. All conditions must have exactly one set of common source tables and validity periods.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0ax OR c21c3ac0ay</para>
            /// </summary>
            [NameInMap("Expression")]
            [Validation(Required=false)]
            public string Expression { get; set; }

        }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The positive integer ID of the target project. In Basic mode, operations are performed in the production environment. In Standard mode, operations are performed in the development environment. You do not need to pass Env separately.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
