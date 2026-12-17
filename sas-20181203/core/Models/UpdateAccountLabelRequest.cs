// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateAccountLabelRequest : TeaModel {
        /// <summary>
        /// <para>The label series, which serves as the label key. Known valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>SasTest</b>: The label series for users in the public preview of attack surface management.</description></item>
        /// <item><description><b>CaasmTask</b>: The label series for users who have run CAASM tasks.
        /// The set of valid values is managed by dynamic configurations. The actual values are subject to the server.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SasTest</para>
        /// </summary>
        [NameInMap("LabelSeries")]
        [Validation(Required=false)]
        public string LabelSeries { get; set; }

        /// <summary>
        /// <para>The list of label values. This parameter is used together with LabelSeries. You can specify up to 100 label values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("LabelTypes")]
        [Validation(Required=false)]
        public List<string> LabelTypes { get; set; }

        /// <summary>
        /// <para>The operation type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>create</b>: Creates a label.</description></item>
        /// <item><description><b>delete</b>: Deletes a label.
        /// The values are case-insensitive. If you specify other values, an invalid parameter error is returned.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>create</para>
        /// </summary>
        [NameInMap("Operation")]
        [Validation(Required=false)]
        public string Operation { get; set; }

    }

}
