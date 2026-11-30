// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class PrimaryKey : TeaModel {
        /// <summary>
        /// <para>The primary key column group.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("columns")]
        [Validation(Required=false)]
        public List<string> Columns { get; set; }

        /// <summary>
        /// <para>The constraint name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pk</para>
        /// </summary>
        [NameInMap("constraintName")]
        [Validation(Required=false)]
        public string ConstraintName { get; set; }

        /// <summary>
        /// <para>CONSTRAINT_TYPE_INVALID;
        /// CONSTRAINT_TYPE_PRIMARY_KEY;
        /// CONSTRAINT_TYPE_UNIQUE;</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CONSTRAINT_TYPE_PRIMARY_KEY</para>
        /// </summary>
        [NameInMap("constraintType")]
        [Validation(Required=false)]
        public string ConstraintType { get; set; }

        /// <summary>
        /// <para>Specifies whether the primary key constraint is enforced by the system.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("enforced")]
        [Validation(Required=false)]
        public bool? Enforced { get; set; }

    }

}
