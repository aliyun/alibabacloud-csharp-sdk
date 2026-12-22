// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class SubmitBizConditionRequest : TeaModel {
        /// <summary>
        /// <para>Required. The ID of the basic or composite business filter. You can obtain the ID from the creation result or by calling the ListBizCondition operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223532</para>
        /// </summary>
        [NameInMap("BizConditionId")]
        [Validation(Required=false)]
        public long? BizConditionId { get; set; }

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
        /// <para>Required. The positive integer ID of the destination project. In basic mode, the operation is performed in the production environment. In standard mode, the operation is performed in the development environment. You do not need to specify the Env parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>Optional. The reason for submission or description of changes. The value can be up to 128 characters in length. If this parameter is not specified, an empty string is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c21c3ac0a</para>
        /// </summary>
        [NameInMap("SubmitComment")]
        [Validation(Required=false)]
        public string SubmitComment { get; set; }

    }

}
