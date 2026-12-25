// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class MountTableToCategoryRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the target leaf category. This parameter and CategoryPath are mutually exclusive, and CategoryId takes precedence. You can call the ListAssetCategories operation to query the ID. If neither CategoryId nor CategoryPath is specified, the table is only unmounted from its existing categories.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("CategoryId")]
        [Validation(Required=false)]
        public long? CategoryId { get; set; }

        /// <summary>
        /// <para>The path of the target category. Separate levels with forward slashes (/). The system locates existing categories level by level, up to four levels deep. The final category must be a leaf category.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Business domain/Transaction/Order</para>
        /// </summary>
        [NameInMap("CategoryPath")]
        [Validation(Required=false)]
        public string CategoryPath { get; set; }

        /// <summary>
        /// <para>Specifies whether to create the categories in the CategoryPath level by level if they do not exist. Default value: false. If this parameter is set to false and the categories do not exist, a 404 error is returned to prevent accidental creation of categories due to incorrect paths.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CreateMissingCategory")]
        [Validation(Required=false)]
        public bool? CreateMissingCategory { get; set; }

        /// <summary>
        /// <para>The database ID. You can call the <a href="https://help.aliyun.com/document_detail/141873.html">ListDatabases</a> operation to obtain the database ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1***</para>
        /// </summary>
        [NameInMap("DbId")]
        [Validation(Required=false)]
        public string DbId { get; set; }

        /// <summary>
        /// <para>The ID of the starting parent category for CategoryPath. If you leave this parameter empty, the search starts from the root category.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("ParentCategoryId")]
        [Validation(Required=false)]
        public long? ParentCategoryId { get; set; }

        /// <summary>
        /// <para>The table name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order_info</para>
        /// </summary>
        [NameInMap("TableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can obtain the tenant ID by moving the pointer over the profile picture in the upper-right corner of the console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
