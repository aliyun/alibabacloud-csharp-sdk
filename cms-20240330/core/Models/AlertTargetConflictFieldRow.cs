// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictFieldRow : TeaModel {
        /// <summary>
        /// <para>Indicates whether the actual content differs based on the comparison at the time of detection. For legacy results, this field may still be true even if the masked values on both sides are identical.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("different")]
        [Validation(Required=false)]
        public bool? Different { get; set; }

        /// <summary>
        /// <para>The opaque reference used to locate the saved field row. It is separate from the original field path text in pathSegments and is not a business value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>config.url</para>
        /// </summary>
        [NameInMap("fieldRef")]
        [Validation(Required=false)]
        public string FieldRef { get; set; }

        /// <summary>
        /// <para>The field label saved during detection. New detections are not masked and are used for plain text rendering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Webhook URL</para>
        /// </summary>
        [NameInMap("label")]
        [Validation(Required=false)]
        public string Label { get; set; }

        /// <summary>
        /// <para>The saved existence, display value, and legacy-compatible masking flag of the left candidate field. New detections retain the original value and type, and the masked flag is fixed to false.</para>
        /// </summary>
        [NameInMap("left")]
        [Validation(Required=false)]
        public AlertTargetConflictFieldValue Left { get; set; }

        /// <summary>
        /// <para>The field path segments saved during detection, which include static field names and original dynamic keys. New detections are not masked or replaced with secure aliases.</para>
        /// </summary>
        [NameInMap("pathSegments")]
        [Validation(Required=false)]
        public List<string> PathSegments { get; set; }

        /// <summary>
        /// <para>The saved existence, display value, and legacy-compatible masking flag of the right candidate field. New detections retain the original value and type, and the masked flag is fixed to false.</para>
        /// </summary>
        [NameInMap("right")]
        [Validation(Required=false)]
        public AlertTargetConflictFieldValue Right { get; set; }

    }

}
