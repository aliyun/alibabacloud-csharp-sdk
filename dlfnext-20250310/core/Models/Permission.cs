// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class Permission : TeaModel {
        /// <summary>
        /// <para>The access type.</para>
        /// </summary>
        [NameInMap("access")]
        [Validation(Required=false)]
        public string Access { get; set; }

        [NameInMap("columnMasking")]
        [Validation(Required=false)]
        public Dictionary<string, ColumnMask> ColumnMasking { get; set; }

        [NameInMap("columns")]
        [Validation(Required=false)]
        public PermissionColumns Columns { get; set; }
        public class PermissionColumns : TeaModel {
            [NameInMap("columnNames")]
            [Validation(Required=false)]
            public List<string> ColumnNames { get; set; }

            [NameInMap("excludedColumnNames")]
            [Validation(Required=false)]
            public List<string> ExcludedColumnNames { get; set; }

        }

        /// <summary>
        /// <para>The database name.</para>
        /// </summary>
        [NameInMap("database")]
        [Validation(Required=false)]
        public string Database { get; set; }

        [NameInMap("expireTime")]
        [Validation(Required=false)]
        public string ExpireTime { get; set; }

        [NameInMap("function")]
        [Validation(Required=false)]
        public string Function { get; set; }

        /// <summary>
        /// <para>The resource descriptor for the user.</para>
        /// </summary>
        [NameInMap("principal")]
        [Validation(Required=false)]
        public string Principal { get; set; }

        /// <summary>
        /// <para>The resource type.</para>
        /// </summary>
        [NameInMap("resourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        [NameInMap("rowFilter")]
        [Validation(Required=false)]
        public RowFilter RowFilter { get; set; }

        /// <summary>
        /// <para>The data table name.</para>
        /// </summary>
        [NameInMap("table")]
        [Validation(Required=false)]
        public string Table { get; set; }

        [NameInMap("view")]
        [Validation(Required=false)]
        public string View { get; set; }

    }

}
