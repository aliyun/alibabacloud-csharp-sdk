// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20171214.Models
{
    public class BaseAttributeInfoDTO : TeaModel {
        /// <summary>
        /// <para>The property categories.</para>
        /// </summary>
        [NameInMap("AttributeCategories")]
        [Validation(Required=false)]
        public List<string> AttributeCategories { get; set; }

        /// <summary>
        /// <para>The property source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELF_DEFINE</para>
        /// </summary>
        [NameInMap("AttributeSource")]
        [Validation(Required=false)]
        public string AttributeSource { get; set; }

        /// <summary>
        /// <para>The property type.</para>
        /// </summary>
        [NameInMap("AttributeType")]
        [Validation(Required=false)]
        public string AttributeType { get; set; }

        /// <summary>
        /// <para>The property code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cpu</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The property description (translated).</para>
        /// 
        /// <b>Example:</b>
        /// <para>实例 CPU 核数</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The property name (translated).</para>
        /// 
        /// <b>Example:</b>
        /// <para>CPU 核数</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The O&amp;M property type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>VPC</para>
        /// </summary>
        [NameInMap("OperationalAttributeType")]
        [Validation(Required=false)]
        public string OperationalAttributeType { get; set; }

        /// <summary>
        /// <para>The unit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>核</para>
        /// </summary>
        [NameInMap("Unit")]
        [Validation(Required=false)]
        public string Unit { get; set; }

        /// <summary>
        /// <para>The value type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>single_string</para>
        /// </summary>
        [NameInMap("ValueType")]
        [Validation(Required=false)]
        public string ValueType { get; set; }

        /// <summary>
        /// <para>The list of property values.</para>
        /// </summary>
        [NameInMap("Values")]
        [Validation(Required=false)]
        public List<AttributeValueInfoDTO> Values { get; set; }

    }

}
