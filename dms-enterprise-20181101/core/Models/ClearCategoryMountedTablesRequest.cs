// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ClearCategoryMountedTablesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the category to be cleared. The category level is not limited. This operation only unmounts all tables under the specified category, including all its descendant categories. The category itself and its hierarchical structure remain unchanged. If the category does not exist, a 404 error is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("CategoryId")]
        [Validation(Required=false)]
        public long? CategoryId { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run. If this parameter is set to true, the system only counts the number of mount relationships and tables to be cleared without actually clearing them. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

    }

}
