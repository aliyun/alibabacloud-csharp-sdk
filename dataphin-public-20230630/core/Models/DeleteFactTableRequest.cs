// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class DeleteFactTableRequest : TeaModel {
        /// <summary>
        /// <para>Optional. The reason for deletion or change description. The value can be up to 128 characters in length. If this parameter is omitted, an empty string is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c21c3ac0a</para>
        /// </summary>
        [NameInMap("DeleteComment")]
        [Validation(Required=false)]
        public string DeleteComment { get; set; }

        /// <summary>
        /// <para>Required. The ModelId of the fact table. You can obtain this value from the FACT row in the response of CreateFactTable or ListLogicalTables.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223390</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public long? ModelId { get; set; }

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
        /// <para>The ID of the operating user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The positive integer ID of the target project. In basic mode, the operation is performed on the production environment. In standard mode, the operation is performed on the development environment. You do not need to specify the Env parameter.</para>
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
