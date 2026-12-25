// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class MetaCategory : TeaModel {
        /// <summary>
        /// <para>The ID of the category.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30000181325</para>
        /// </summary>
        [NameInMap("CategoryId")]
        [Validation(Required=false)]
        public long? CategoryId { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-08-13 10:02:02</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The category level. The root category is 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Depth")]
        [Validation(Required=false)]
        public int? Depth { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The category name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The user IDs of the owners. Multiple user IDs are separated by commas. You can obtain the UserId value by calling the <a href="https://help.aliyun.com/document_detail/147098.html">GetUser</a> or <a href="https://help.aliyun.com/document_detail/141938.html">ListUsers</a> operation.</para>
        /// <remarks>
        /// <para>The parameter name for the user ID is UserId.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("OwnerIds")]
        [Validation(Required=false)]
        public List<long?> OwnerIds { get; set; }

        /// <summary>
        /// <para>The nickname of the owner.</para>
        /// </summary>
        [NameInMap("OwnerNickNames")]
        [Validation(Required=false)]
        public List<string> OwnerNickNames { get; set; }

        /// <summary>
        /// <para>The parent category ID. This value is empty for the root category.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30000322682</para>
        /// </summary>
        [NameInMap("ParentCategoryId")]
        [Validation(Required=false)]
        public long? ParentCategoryId { get; set; }

        /// <summary>
        /// <para>The remarks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asdasdasda</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

    }

}
