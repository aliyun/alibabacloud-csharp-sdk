// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateAccountLabelRequest : TeaModel {
        /// <summary>
        /// <para>The label series (label key). Known valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>SasTest</b>: the label series for users in the public preview of Attack Surface Management.</description></item>
        /// <item><description><b>CaasmTask</b>: the label series for users who have run CAASM.
        /// The set of valid values is managed through dynamic configuration. The actual values are subject to the server.</description></item>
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
        /// <para>The list of label values. This parameter is used in conjunction with LabelSeries. You can specify up to 100 values.</para>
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
        /// The values are case-insensitive. Other values return an invalid parameter error.</description></item>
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
