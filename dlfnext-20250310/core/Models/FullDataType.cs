// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class FullDataType : TeaModel {
        /// <summary>
        /// <para>The data type.</para>
        /// </summary>
        [NameInMap("element")]
        [Validation(Required=false)]
        public FullDataType Element { get; set; }

        /// <summary>
        /// <para>The list of field definitions. This parameter is required when the type is ROW.</para>
        /// </summary>
        [NameInMap("fields")]
        [Validation(Required=false)]
        public List<DataField> Fields { get; set; }

        /// <summary>
        /// <para>The data type of the key. This parameter is required when the type is MAP.</para>
        /// </summary>
        [NameInMap("key")]
        [Validation(Required=false)]
        public FullDataType Key { get; set; }

        /// <summary>
        /// <para>The data type of the element. This parameter is required when the type is ARRAY or MULTISET.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STRING</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The data type of the value. This parameter is required when the type is MAP.</para>
        /// </summary>
        [NameInMap("value")]
        [Validation(Required=false)]
        public FullDataType Value { get; set; }

    }

}
