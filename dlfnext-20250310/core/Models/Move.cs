// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class Move : TeaModel {
        /// <summary>
        /// <para>The name of the field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>other_col_test</para>
        /// </summary>
        [NameInMap("fieldName")]
        [Validation(Required=false)]
        public string FieldName { get; set; }

        /// <summary>
        /// <para>The name of the reference field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>col_test</para>
        /// </summary>
        [NameInMap("referenceFieldName")]
        [Validation(Required=false)]
        public string ReferenceFieldName { get; set; }

        /// <summary>
        /// <para>The type of shift.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FIRST</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
